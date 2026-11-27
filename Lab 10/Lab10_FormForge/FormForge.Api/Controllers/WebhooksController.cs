using FormForge.Api.Data;
using FormForge.Api.Dtos;
using FormForge.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Api.Controllers;

/// <summary>UC-07 Manage webhooks (FR-14, FR-15).</summary>
[Route("api/forms/{formId}/webhooks")]
[Tags("6. Webhooks")]
public class WebhooksController(AppDbContext db) : OwnerControllerBase(db)
{
    /// <summary>List the form's webhooks.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<WebhookResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(string formId, CancellationToken ct)
    {
        if (await FindOwnedFormAsync(formId, ct) is null) return NotFound(new ErrorResponse("Form not found."));

        var hooks = await Db.Webhooks.Where(w => w.FormId == formId)
            .OrderBy(w => w.Id).ToListAsync(ct);
        return Ok(hooks.Select(ToResponse).ToList());
    }

    /// <summary>Add a webhook URL (http or https only). Tip: get a free test URL from webhook.site.</summary>
    /// <response code="201">Webhook added.</response>
    /// <response code="400">Invalid URL.</response>
    [HttpPost]
    [ProducesResponseType(typeof(WebhookResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Add(string formId, AddWebhookRequest req, CancellationToken ct)
    {
        if (await FindOwnedFormAsync(formId, ct) is null) return NotFound(new ErrorResponse("Form not found."));

        if (!Uri.TryCreate(req.Url.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            return BadRequest(new ErrorResponse("Webhook URL must be an absolute http or https URL."));

        var hook = new Webhook { FormId = formId, Url = uri.ToString(), IsActive = true };
        Db.Webhooks.Add(hook);
        await Db.SaveChangesAsync(ct);

        return StatusCode(StatusCodes.Status201Created, ToResponse(hook));
    }

    /// <summary>Remove a webhook.</summary>
    [HttpDelete("{webhookId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(string formId, int webhookId, CancellationToken ct)
    {
        if (await FindOwnedFormAsync(formId, ct) is null) return NotFound(new ErrorResponse("Form not found."));

        var hook = await Db.Webhooks.FirstOrDefaultAsync(w => w.Id == webhookId && w.FormId == formId, ct);
        if (hook is null) return NotFound(new ErrorResponse("Webhook not found."));

        Db.Webhooks.Remove(hook);
        await Db.SaveChangesAsync(ct);
        return NoContent();
    }

    /// <summary>Delivery log: HTTP status of each attempt, newest first (FR-15).</summary>
    [HttpGet("logs")]
    [ProducesResponseType(typeof(List<WebhookLogResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Logs(string formId, CancellationToken ct)
    {
        if (await FindOwnedFormAsync(formId, ct) is null) return NotFound(new ErrorResponse("Form not found."));

        var logs = await Db.WebhookLogs
            .Where(l => l.Webhook!.FormId == formId)
            .OrderByDescending(l => l.CreatedAt).Take(100)
            .Select(l => new WebhookLogResponse(l.Id, l.WebhookId, l.SubmissionId, l.StatusCode, l.Success, l.Error, l.CreatedAt))
            .ToListAsync(ct);
        return Ok(logs);
    }

    private static WebhookResponse ToResponse(Webhook w) => new(w.Id, w.FormId, w.Url, w.IsActive, w.CreatedAt);
}
