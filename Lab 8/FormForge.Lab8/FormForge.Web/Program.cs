using FormForge.Web.Data;
using FormForge.Web.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(o => o.Conventions.AddPageRoute("/Forms/Index", ""));
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IFormRepository, FormRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    DbSeeder.Initialize(scope.ServiceProvider.GetRequiredService<AppDbContext>());

if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Error");
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.Run();
