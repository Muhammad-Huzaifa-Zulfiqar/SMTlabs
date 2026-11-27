using FormForge.RazorCrud.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Razor Pages + EF Core with MS SQL Server
builder.Services.AddRazorPages();
builder.Services.AddDbContext<FormForgeContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FormForgeContext")
        ?? throw new InvalidOperationException("Connection string 'FormForgeContext' not found.")));

var app = builder.Build();

// Create the database on first run and add sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FormForgeContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
