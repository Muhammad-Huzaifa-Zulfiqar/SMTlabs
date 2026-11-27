using FormForge.RazorCrud.Models;

namespace FormForge.RazorCrud.Data;

public static class SeedData
{
    public static void Initialize(FormForgeContext db)
    {
        if (db.Forms.Any()) return; // already seeded

        var contact = new Form { Name = "Contact Form", Description = "Main website contact form",
            NotificationEmail = "owner@formforge.dev", AllowedDomain = "example.com" };
        var newsletter = new Form { Name = "Newsletter Signup", Description = "Footer newsletter box",
            NotificationEmail = "owner@formforge.dev", RecaptchaEnabled = true };

        db.Forms.AddRange(contact, newsletter);
        db.Submissions.AddRange(
            new Submission { Form = contact, SenderName = "Ali Khan", SenderEmail = "ali@example.com", Message = "Hello, I need a quote." },
            new Submission { Form = contact, SenderName = "Sara Ahmed", SenderEmail = "sara@example.com", Message = "Great website!" },
            new Submission { Form = contact, SenderName = "Bot", SenderEmail = "bot@spam.test", Message = "Buy cheap stuff", IsSpam = true },
            new Submission { Form = newsletter, SenderName = "Usman Raza", SenderEmail = "usman@example.com", Message = "Please subscribe me." });
        db.SaveChanges();
    }
}
