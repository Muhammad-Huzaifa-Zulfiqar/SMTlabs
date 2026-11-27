using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FormForge.Api.Data;
using FormForge.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FormForge.Api.Services;

// ------------------------------------------------------------------
// JWT tokens for signed-in Form Owners (UC-02)
// ------------------------------------------------------------------
public class JwtTokenService(IConfiguration config)
{
    public (string Token, DateTime ExpiresAt) Create(AppUser user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var expires = DateTime.UtcNow.AddMinutes(config.GetValue<int>("Jwt:ExpiresMinutes", 120));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("plan", user.Plan)
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}

// ------------------------------------------------------------------
// NFR-10: only a salted SHA-256 hash of the IP is stored
// ------------------------------------------------------------------
public class IpHasher(IConfiguration config)
{
    private readonly string _salt = config["Security:IpSalt"] ?? "change-this-salt";

    public string Hash(string ip)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(_salt + ip));
        return Convert.ToHexString(bytes).ToLowerInvariant(); // 64 hex chars
    }
}

// ------------------------------------------------------------------
// FR-4 / NFR-9: 5 submissions per minute per hashed IP per form
// Sliding one-minute window, kept in memory (singleton).
// ------------------------------------------------------------------
public class SubmissionRateLimiter(IConfiguration config)
{
    private readonly ConcurrentDictionary<string, Queue<DateTime>> _hits = new();
    private readonly int _limit = config.GetValue<int>("Security:SubmissionsPerMinute", 5);
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public bool TryAcquire(string formId, string ipHash)
    {
        var now = DateTime.UtcNow;
        var queue = _hits.GetOrAdd($"{formId}:{ipHash}", _ => new Queue<DateTime>());

        lock (queue)
        {
            while (queue.Count > 0 && now - queue.Peek() >= Window)
                queue.Dequeue();

            if (queue.Count >= _limit)
                return false;

            queue.Enqueue(now);
            return true;
        }
    }
}

// ------------------------------------------------------------------
// FR-5: reCAPTCHA verification (Google siteverify)
// ------------------------------------------------------------------
public interface IRecaptchaVerifier
{
    Task<bool> VerifyAsync(string? token, string remoteIp, CancellationToken ct);
}

public class GoogleRecaptchaVerifier(HttpClient http, IConfiguration config, ILogger<GoogleRecaptchaVerifier> logger) : IRecaptchaVerifier
{
    public async Task<bool> VerifyAsync(string? token, string remoteIp, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(token)) return false;

        var secret = config["Recaptcha:SecretKey"];
        if (string.IsNullOrWhiteSpace(secret))
        {
            logger.LogWarning("reCAPTCHA is enabled on a form but Recaptcha:SecretKey is not configured.");
            return false;
        }

        try
        {
            using var body = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["secret"] = secret,
                ["response"] = token,
                ["remoteip"] = remoteIp
            });
            using var resp = await http.PostAsync("https://www.google.com/recaptcha/api/siteverify", body, ct);
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
            return doc.RootElement.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.True;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "reCAPTCHA verification call failed.");
            return false;
        }
    }
}

// ------------------------------------------------------------------
// FR-16 / UC-08: owner email notification.
// Lab version logs the email instead of calling Resend.
// ------------------------------------------------------------------
public interface INotificationService
{
    Task NotifyAsync(Form form, Submission submission, IReadOnlyDictionary<string, string?> data, CancellationToken ct);
}

public class LoggingEmailNotificationService(ILogger<LoggingEmailNotificationService> logger) : INotificationService
{
    public Task NotifyAsync(Form form, Submission submission, IReadOnlyDictionary<string, string?> data, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(form.NotificationEmail)) return Task.CompletedTask;

        var fields = string.Join(", ", data.Select(kv => $"{kv.Key}={kv.Value}"));
        logger.LogInformation("[EMAIL] To: {To} | Subject: New submission on '{Form}' | Fields: {Fields}",
            form.NotificationEmail, form.Name, fields);
        return Task.CompletedTask;
    }
}

// ------------------------------------------------------------------
// FR-15 / UC-07: deliver submission to active webhooks and log status.
// Failures are logged; the submission stays stored (NFR-11).
// ------------------------------------------------------------------
public class WebhookDispatcher(AppDbContext db, IHttpClientFactory httpFactory, ILogger<WebhookDispatcher> logger)
{
    public async Task DispatchAsync(Form form, Submission submission, IReadOnlyDictionary<string, string?> data, CancellationToken ct)
    {
        var hooks = await db.Webhooks.Where(w => w.FormId == form.Id && w.IsActive).ToListAsync(ct);
        if (hooks.Count == 0) return;

        var client = httpFactory.CreateClient("webhooks");
        var payload = new
        {
            formId = form.Id,
            formName = form.Name,
            submissionId = submission.Id,
            submittedAt = submission.CreatedAt,
            data
        };

        foreach (var hook in hooks)
        {
            var log = new WebhookLog { WebhookId = hook.Id, SubmissionId = submission.Id };
            try
            {
                using var resp = await client.PostAsJsonAsync(hook.Url, payload, ct);
                log.StatusCode = (int)resp.StatusCode;
                log.Success = resp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                log.Success = false;
                log.Error = ex.Message.Length > 500 ? ex.Message[..500] : ex.Message;
                logger.LogWarning("Webhook {Id} delivery failed: {Error}", hook.Id, log.Error);
            }
            db.WebhookLogs.Add(log);
        }

        try { await db.SaveChangesAsync(ct); }
        catch (Exception ex) { logger.LogError(ex, "Could not save webhook logs."); }
    }
}
