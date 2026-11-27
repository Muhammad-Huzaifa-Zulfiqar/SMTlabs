using FormForge.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Web.Data;

public static class DbSeeder
{
    public static void Initialize(AppDbContext db)
    {
        // Use migrations when they exist, otherwise create the schema directly.
        if (db.Database.GetMigrations().Any()) db.Database.Migrate();
        else db.Database.EnsureCreated();

        if (db.Forms.Any()) return;

        db.Forms.AddRange(
            new Form { Name = "Contact Us", NotificationEmail = "owner@example.com",
                       AllowedDomain = "example.com", RecaptchaEnabled = true,
                       CreatedAt = DateTime.UtcNow.AddDays(-3) },
            new Form { Name = "Newsletter Signup", NotificationEmail = "news@example.com",
                       CreatedAt = DateTime.UtcNow.AddDays(-2) },
            new Form { Name = "Feedback Survey", AllowedDomain = "mysite.org",
                       CreatedAt = DateTime.UtcNow.AddDays(-1) });
        db.SaveChanges();
    }
}
