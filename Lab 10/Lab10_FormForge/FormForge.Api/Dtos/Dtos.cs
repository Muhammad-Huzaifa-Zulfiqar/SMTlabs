using System.ComponentModel.DataAnnotations;

namespace FormForge.Api.Dtos;

// ---------- Auth (UC-02) ----------

public class RegisterRequest
{
    /// <example>owner@formforge.dev</example>
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    /// <example>Passw0rd!</example>
    [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be 8 to 100 characters.")]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    /// <example>owner@formforge.dev</example>
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <example>Passw0rd!</example>
    [Required]
    public string Password { get; set; } = string.Empty;
}

public record AuthResponse(int UserId, string Email, string Plan, string Token, DateTime ExpiresAt);

public record AccountResponse(int UserId, string Email, string Plan, int MonthlyQuota, int UsedThisMonth, DateTime CreatedAt);

// ---------- Forms (UC-03 / UC-04) ----------

public class CreateFormRequest
{
    /// <example>Contact Form</example>
    [Required(ErrorMessage = "Form name is required."), StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
}

public class RenameFormRequest
{
    /// <example>Contact Us (Main Site)</example>
    [Required(ErrorMessage = "Form name is required."), StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
}

public class FormSettingsRequest
{
    /// <summary>Where new-submission emails go. Send null to clear.</summary>
    /// <example>owner@formforge.dev</example>
    [EmailAddress, StringLength(256)]
    public string? NotificationEmail { get; set; }

    /// <summary>Only this domain (and its sub-domains) may post to the form and be used in _redirect. Send null to clear.</summary>
    /// <example>example.com</example>
    [RegularExpression(@"^(?=.{1,253}$)(?!-)[A-Za-z0-9-]{1,63}(?<!-)(\.(?!-)[A-Za-z0-9-]{1,63}(?<!-))+$",
        ErrorMessage = "AllowedDomain must be a valid domain such as example.com (no http://, no path).")]
    public string? AllowedDomain { get; set; }

    /// <example>false</example>
    public bool RecaptchaEnabled { get; set; }
}

public record FormResponse(
    string Id,
    string Name,
    string EndpointUrl,
    string? NotificationEmail,
    string? AllowedDomain,
    bool RecaptchaEnabled,
    int SubmissionCount,
    DateTime CreatedAt);

// ---------- Submissions (UC-01 / UC-05 / UC-06) ----------

public record SubmitResult(bool Ok, string Message);

public record SubmissionResponse(long Id, string FormId, bool IsSpam, Dictionary<string, string?> Data, DateTime CreatedAt);

public record SubmissionListResponse(string FormId, int Total, int Page, int PageSize, string? Message, List<SubmissionResponse> Items);

// ---------- Webhooks (UC-07) ----------

public class AddWebhookRequest
{
    /// <example>https://webhook.site/your-unique-id</example>
    [Required, Url, StringLength(2048)]
    public string Url { get; set; } = string.Empty;
}

public record WebhookResponse(int Id, string FormId, string Url, bool IsActive, DateTime CreatedAt);

public record WebhookLogResponse(long Id, int WebhookId, long SubmissionId, int? StatusCode, bool Success, string? Error, DateTime CreatedAt);

// ---------- Common ----------

public record ErrorResponse(string Error);
