using System.Text.Json;
using FormForge.Api.Data;
using FormForge.Api.Dtos;
using FormForge.Api.Models;
using FormForge.Api.Services;
using FormForge.Api.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Api.Controllers;

/// <summary>
/// UC-01 Submit form. The Visitor's browser posts the static site's form here.
/// Covers FR-1 to FR-8 and fixes the known issues listed in the requirements document.
/// </summary>
[ApiController]
[Route("f")]
[AllowAnonymous]
[EnableCors("PublicForms")]
[Tags("4. Public Submission (Visitor)")]
public class PublicSubmitController(
    AppDbContext db,
    SubmissionRateLimiter rateLimiter,
    IpHasher ipHasher,
    IRecaptchaVerifier recaptcha,
    INotificationService notifier,
    WebhookDispatcher webhooks,
    ILogger<PublicSubmitController> logger) : ControllerBase
{
    private const string HoneypotField = "_gotcha";
    private const string RedirectField = "_redirect";
    private const string RecaptchaField = "g-recaptcha-response";
    private const long MaxBodyBytes = 1_048_576; // NFR-13: 1 MB

    /// <summary>Submit data to a form (JSON or form-encoded). No login needed.</summary>
    /// <remarks>
    /// Order of checks: form exists (404) → allowed domain (403) → rate limit 5/min per IP (429) →
    /// valid body (400) → honeypot spam (stored as spam, still 200) → reCAPTCHA (400) →
    /// monthly quota (402) → store → email + webhooks → optional redirect (302).
    /// </remarks>
    /// <response code="200">Submission received (also returned for spam, so bots are not told).</response>
    /// <response code="302">Redirect to a valid _redirect URL on the form's allowed domain.</response>
    /// <response code="400">Body is not a JSON object / form fields, or reCAPTCHA failed.</response>
    /// <response code="402">Owner's monthly quota reached.</response>
    /// <response code="403">Request comes from a domain the form does not allow.</response>
    /// <response code="404">Form id does not exist.</response>
    /// <response code="413">Body larger than 1 MB.</response>
    /// <response code="429">More than 5 submissions in a minute from this IP for this form.</response>
    [HttpPost("{id}")]
    [RequestSizeLimit(MaxBodyBytes)]
    [RequestFormLimits(ValueLengthLimit = (int)MaxBodyBytes, MultipartBodyLengthLimit = MaxBodyBytes)]
    [SubmissionRequestBody]
    [Produces("application/json")]
    [ProducesResponseType(typeof(SubmitResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status402PaymentRequired)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Submit(string id, CancellationToken ct)
    {
        // FR-2: unknown form id → 404
        var form = await db.Forms.Include(f => f.Owner).FirstOrDefaultAsync(f => f.Id == id, ct);
        if (form is null) return NotFound(new ErrorResponse("Form not found."));

        // FR-11: allowed domain check (Origin / Referer header)
        if (!string.IsNullOrWhiteSpace(form.AllowedDomain) && !RequestFromAllowedDomain(form.AllowedDomain))
            return StatusCode(StatusCodes.Status403Forbidden,
                new ErrorResponse($"Submissions to this form are only accepted from {form.AllowedDomain}."));

        // FR-4 / NFR-9: rate limit BEFORE anything is stored (fixes known issue: spam rows stored before rate limit)
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var ipHash = ipHasher.Hash(ip);
        if (!rateLimiter.TryAcquire(form.Id, ipHash))
            return StatusCode(StatusCodes.Status429TooManyRequests,
                new ErrorResponse("Too many submissions. Please wait a minute and try again."));

        // FR-1: read JSON or form-encoded body; NFR-13: 1 MB limit
        if (Request.ContentLength > MaxBodyBytes)
            return StatusCode(StatusCodes.Status413PayloadTooLarge, new ErrorResponse("Request body must be 1 MB or smaller."));

        Dictionary<string, string?>? fields;
        try
        {
            fields = await ReadFieldsAsync(ct);
        }
        catch (BadHttpRequestException ex) when (ex.StatusCode == StatusCodes.Status413PayloadTooLarge)
        {
            return StatusCode(StatusCodes.Status413PayloadTooLarge, new ErrorResponse("Request body must be 1 MB or smaller."));
        }

        // Fixes known issue: a JSON body of null or an array now returns 400 instead of 500
        if (fields is null)
            return BadRequest(new ErrorResponse(
                "Body must be a JSON object or form-encoded fields (Content-Type application/json or application/x-www-form-urlencoded)."));

        fields.TryGetValue(RedirectField, out var redirectValue);
        fields.TryGetValue(RecaptchaField, out var recaptchaToken);
        var isSpam = fields.TryGetValue(HoneypotField, out var honeypot) && !string.IsNullOrWhiteSpace(honeypot);

        // Store only the visitor's real fields
        var data = fields
            .Where(kv => kv.Key != HoneypotField && kv.Key != RedirectField && kv.Key != RecaptchaField)
            .ToDictionary(kv => kv.Key, kv => kv.Value);

        var submission = new Submission
        {
            FormId = form.Id,
            DataJson = JsonSerializer.Serialize(data),
            IpHash = ipHash,
            IsSpam = isSpam
        };

        // FR-3: honeypot filled → store as spam, reply OK, skip the remaining steps
        if (isSpam)
        {
            db.Submissions.Add(submission);
            await db.SaveChangesAsync(ct);
            return Ok(new SubmitResult(true, "Submission received."));
        }

        // FR-5: reCAPTCHA for forms that enable it
        if (form.RecaptchaEnabled && !await recaptcha.VerifyAsync(recaptchaToken, ip, ct))
            return BadRequest(new ErrorResponse("reCAPTCHA verification failed."));

        // FR-6 / NFR-12: monthly quota for non-spam submissions
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var used = await db.Submissions.CountAsync(
            s => !s.IsSpam && s.Form!.OwnerId == form.OwnerId && s.CreatedAt >= monthStart, ct);
        if (used >= form.Owner!.MonthlyQuota)
            return StatusCode(StatusCodes.Status402PaymentRequired,
                new ErrorResponse("This form's monthly submission quota has been reached."));

        // FR-7: store as JSON with form id, spam flag and hashed IP
        db.Submissions.Add(submission);
        await db.SaveChangesAsync(ct);

        // FR-16 + FR-15: notifications never lose the stored submission (NFR-11)
        try { await notifier.NotifyAsync(form, submission, data, ct); }
        catch (Exception ex) { logger.LogError(ex, "Email notification failed for submission {Id}", submission.Id); }

        try { await webhooks.DispatchAsync(form, submission, data, ct); }
        catch (Exception ex) { logger.LogError(ex, "Webhook dispatch failed for submission {Id}", submission.Id); }

        // FR-8: redirect only to a safe URL (fixes the open-redirect issue)
        if (TryGetSafeRedirect(redirectValue, form.AllowedDomain, out var target))
            return Redirect(target);

        return Ok(new SubmitResult(true, "Submission received."));
    }

    /// <summary>Returns null when the body is not a JSON object or form fields.</summary>
    private async Task<Dictionary<string, string?>?> ReadFieldsAsync(CancellationToken ct)
    {
        if (Request.HasFormContentType)
        {
            var form = await Request.ReadFormAsync(ct);
            return form.ToDictionary(kv => kv.Key, kv => (string?)kv.Value.ToString());
        }

        var contentType = Request.ContentType ?? string.Empty;
        if (!contentType.Contains("json", StringComparison.OrdinalIgnoreCase))
            return null;

        try
        {
            using var doc = await JsonDocument.ParseAsync(Request.Body, cancellationToken: ct);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return null; // null, array, number, string → 400

            var result = new Dictionary<string, string?>();
            foreach (var p in doc.RootElement.EnumerateObject())
            {
                result[p.Name] = p.Value.ValueKind switch
                {
                    JsonValueKind.String => p.Value.GetString(),
                    JsonValueKind.Null => null,
                    _ => p.Value.GetRawText()
                };
            }
            return result;
        }
        catch (JsonException)
        {
            return null; // malformed JSON → 400
        }
    }

    private bool RequestFromAllowedDomain(string allowedDomain)
    {
        var source = Request.Headers.Origin.ToString();
        if (string.IsNullOrEmpty(source)) source = Request.Headers.Referer.ToString();
        if (string.IsNullOrEmpty(source)) return true; // server-to-server / curl: nothing to check

        return Uri.TryCreate(source, UriKind.Absolute, out var uri) && HostMatches(uri.Host, allowedDomain);
    }

    private static bool TryGetSafeRedirect(string? value, string? allowedDomain, out string target)
    {
        target = string.Empty;
        if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(allowedDomain)) return false;
        if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri)) return false;
        if (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) return false;
        if (!HostMatches(uri.Host, allowedDomain)) return false;

        target = uri.ToString();
        return true;
    }

    private static bool HostMatches(string host, string domain) =>
        host.Equals(domain, StringComparison.OrdinalIgnoreCase) ||
        host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase);
}
