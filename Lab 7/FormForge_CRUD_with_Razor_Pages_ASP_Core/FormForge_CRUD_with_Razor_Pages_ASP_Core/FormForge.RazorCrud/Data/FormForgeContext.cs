using FormForge.RazorCrud.Models;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Data;

public class FormForgeContext(DbContextOptions<FormForgeContext> options) : DbContext(options)
{
    public DbSet<Form> Forms => Set<Form>();
    public DbSet<Submission> Submissions => Set<Submission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Form>().ToTable("Forms");
        modelBuilder.Entity<Submission>().ToTable("Submissions")
            .HasOne(s => s.Form)
            .WithMany(f => f.Submissions)
            .HasForeignKey(s => s.FormId)
            .OnDelete(DeleteBehavior.Cascade); // deleting a form deletes its submissions (UC-03)
    }
}
