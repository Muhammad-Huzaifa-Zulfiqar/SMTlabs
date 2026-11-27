namespace FormForge.Api.Models;

/// <summary>A registered Form Owner (UC-02).</summary>
public class AppUser
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;

    /// <summary>Salted PBKDF2 hash produced by ASP.NET Core PasswordHasher. Plain passwords are never stored.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>"Free" or "Paid" (UC-09).</summary>
    public string Plan { get; set; } = PlanNames.Free;

    /// <summary>Non-spam submissions allowed per calendar month (NFR-12).</summary>
    public int MonthlyQuota { get; set; } = PlanNames.FreeQuota;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Form> Forms { get; set; } = new();
}

public static class PlanNames
{
    public const string Free = "Free";
    public const string Paid = "Paid";
    public const int FreeQuota = 50;
    public const int PaidQuota = 1000;
}

/// <summary>A form owned by a Form Owner. Its public endpoint is /f/{Id} (FR-1).</summary>
public class Form
{
    /// <summary>Short random id used in the public endpoint URL.</summary>
    public string Id { get; set; } = string.Empty;

    public int OwnerId { get; set; }
    public AppUser? Owner { get; set; }

    public string Name { get; set; } = string.Empty;

    // Settings (FR-11 / UC-04)
    public string? NotificationEmail { get; set; }
    public string? AllowedDomain { get; set; }
    public bool RecaptchaEnabled { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Submission> Submissions { get; set; } = new();
    public List<Webhook> Webhooks { get; set; } = new();
}

/// <summary>Data a visitor posted to a form (FR-7).</summary>
public class Submission
{
    public long Id { get; set; }

    public string FormId { get; set; } = string.Empty;
    public Form? Form { get; set; }

    /// <summary>Submitted fields stored as a JSON object.</summary>
    public string DataJson { get; set; } = "{}";

    public bool IsSpam { get; set; }

    /// <summary>Salted SHA-256 hash of the visitor IP. Raw IPs are never stored (NFR-10).</summary>
    public string IpHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>An owner-defined URL that receives each non-spam submission (FR-14 / UC-07).</summary>
public class Webhook
{
    public int Id { get; set; }

    public string FormId { get; set; } = string.Empty;
    public Form? Form { get; set; }

    public string Url { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<WebhookLog> Logs { get; set; } = new();
}

/// <summary>One delivery attempt of a submission to a webhook (FR-15).</summary>
public class WebhookLog
{
    public long Id { get; set; }

    public int WebhookId { get; set; }
    public Webhook? Webhook { get; set; }

    /// <summary>Plain column (no foreign key) to avoid multiple cascade paths in SQL Server.</summary>
    public long SubmissionId { get; set; }

    public int? StatusCode { get; set; }
    public bool Success { get; set; }
    public string? Error { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
