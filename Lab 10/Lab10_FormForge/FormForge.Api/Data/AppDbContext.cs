using FormForge.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Form> Forms => Set<Form>();
    public DbSet<Submission> Submissions => Set<Submission>();
    public DbSet<Webhook> Webhooks => Set<Webhook>();
    public DbSet<WebhookLog> WebhookLogs => Set<WebhookLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<AppUser>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.PasswordHash).IsRequired();
            e.Property(x => x.Plan).HasMaxLength(20).IsRequired();
        });

        b.Entity<Form>(e =>
        {
            e.ToTable("Forms");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(12);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.NotificationEmail).HasMaxLength(256);
            e.Property(x => x.AllowedDomain).HasMaxLength(253);
            e.HasOne(x => x.Owner)
             .WithMany(u => u.Forms)
             .HasForeignKey(x => x.OwnerId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Submission>(e =>
        {
            e.ToTable("Submissions");
            e.HasKey(x => x.Id);
            e.Property(x => x.DataJson).IsRequired();
            e.Property(x => x.IpHash).HasMaxLength(64).IsRequired();
            e.HasIndex(x => new { x.FormId, x.CreatedAt });
            // UC-03: deleting a form removes its submissions
            e.HasOne(x => x.Form)
             .WithMany(f => f.Submissions)
             .HasForeignKey(x => x.FormId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Webhook>(e =>
        {
            e.ToTable("Webhooks");
            e.HasKey(x => x.Id);
            e.Property(x => x.Url).HasMaxLength(2048).IsRequired();
            // UC-03: deleting a form removes its webhooks
            e.HasOne(x => x.Form)
             .WithMany(f => f.Webhooks)
             .HasForeignKey(x => x.FormId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<WebhookLog>(e =>
        {
            e.ToTable("WebhookLogs");
            e.HasKey(x => x.Id);
            e.Property(x => x.Error).HasMaxLength(500);
            e.HasOne(x => x.Webhook)
             .WithMany(w => w.Logs)
             .HasForeignKey(x => x.WebhookId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
