using System.ComponentModel.DataAnnotations;

namespace FormForge.RazorCrud.Models;

/// <summary>Data a visitor sent to a form (UC-01, UC-05).</summary>
public class Submission
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please select a form.")]
    [Display(Name = "Form")]
    public int FormId { get; set; }
    public Form? Form { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Sender Name")]
    public string SenderName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    [Display(Name = "Sender Email")]
    public string SenderEmail { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    [DataType(DataType.MultilineText)]
    public string Message { get; set; } = string.Empty;

    [Display(Name = "Spam")]
    public bool IsSpam { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Submitted At")]
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
}
