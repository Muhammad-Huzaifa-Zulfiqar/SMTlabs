using FormForge.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Form> Forms => Set<Form>();
}
