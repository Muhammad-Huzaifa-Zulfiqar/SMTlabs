using System.ComponentModel.DataAnnotations;

namespace FormForge.Web.Models;

public class Form
{
    public Guid Id { get; set; } = Guid.NewGuid();   // used in /f/{id}

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [EmailAddress, Display(Name = "Notification email")]
    public string? NotificationEmail { get; set; }

    [Display(Name = "Allowed domain")]
    [RegularExpression(@"^([a-z0-9-]+\.)+[a-z]{2,}$",
        ErrorMessage = "Enter a domain like example.com")]
    public string? AllowedDomain { get; set; }

    [Display(Name = "Enable reCAPTCHA")]
    public bool RecaptchaEnabled { get; set; }

    [Display(Name = "Created")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
