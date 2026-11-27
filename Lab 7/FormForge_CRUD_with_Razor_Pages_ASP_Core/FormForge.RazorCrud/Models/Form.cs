using System.ComponentModel.DataAnnotations;

namespace FormForge.RazorCrud.Models;

/// <summary>A form created by a FormForge owner (UC-03, UC-04).</summary>
public class Form
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Form name is required.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Form Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(256)]
    [Display(Name = "Notification Email")]
    public string? NotificationEmail { get; set; }

    [StringLength(253)]
    [RegularExpression(@"^([A-Za-z0-9-]+\.)+[A-Za-z]{2,}$", ErrorMessage = "Enter a domain like example.com (no http://).")]
    [Display(Name = "Allowed Domain")]
    public string? AllowedDomain { get; set; }

    [Display(Name = "reCAPTCHA Enabled")]
    public bool RecaptchaEnabled { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [DataType(DataType.DateTime)]
    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<Submission> Submissions { get; set; } = new();
}
