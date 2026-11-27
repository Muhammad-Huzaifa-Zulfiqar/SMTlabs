using System.Reflection;
using System.Text;
using FormForge.Api.Data;
using FormForge.Api.Models;
using FormForge.Api.Services;
using FormForge.Api.Swagger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------- Database: MS SQL Server via Entity Framework Core ----------
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("FormForgeDb")));

// ---------- Application services ----------
builder.Services.AddSingleton<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddSingleton<IpHasher>();
builder.Services.AddSingleton<SubmissionRateLimiter>();
builder.Services.AddScoped<INotificationService, LoggingEmailNotificationService>();
builder.Services.AddScoped<WebhookDispatcher>();
builder.Services.AddHttpClient<IRecaptchaVerifier, GoogleRecaptchaVerifier>(c => c.Timeout = TimeSpan.FromSeconds(5));
builder.Services.AddHttpClient("webhooks", c => c.Timeout = TimeSpan.FromSeconds(5));

// ---------- JWT authentication ----------
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

// ---------- CORS: static websites on any origin post to /f/{id} ----------
builder.Services.AddCors(o => o.AddPolicy("PublicForms", p => p.AllowAnyOrigin().AllowAnyHeader().WithMethods("POST")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ---------- Swagger / OpenAPI (Part B) ----------
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FormForge REST API",
        Version = "v1",
        Description = "Lab 10 – Hosted form backend for static websites. ASP.NET Core 8 Web API + MS SQL Server.\n\n" +
                      "**How to test:** 1) POST /api/auth/register  2) copy `token`  3) click **Authorize** and paste it  " +
                      "4) create a form  5) POST to /f/{id} as a visitor  6) view or export submissions."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste only the token (without the word Bearer)."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });

    c.OperationFilter<SubmissionBodyOperationFilter>();

    var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(xml)) c.IncludeXmlComments(xml);
});

var app = builder.Build();

// Create the database and tables on first run (or run Database/FormForgeDb.sql yourself).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Fixes known issue: never return raw database error text to clients
app.UseExceptionHandler(errorApp => errorApp.Run(async ctx =>
{
    ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
    ctx.Response.ContentType = "application/problem+json";
    await ctx.Response.WriteAsJsonAsync(new
    {
        title = "An unexpected error occurred. Please try again later.",
        status = 500
    });
}));

// Swagger is enabled in every environment so it can be shown in the lab
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FormForge API v1");
    c.DocumentTitle = "FormForge API – Swagger";
    c.DisplayRequestDuration();
});

app.UseHttpsRedirection(); // NFR-5
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// NFR-3: health route for an uptime monitor
app.MapGet("/health", () => Results.Ok(new { status = "healthy", time = DateTime.UtcNow }))
   .WithTags("0. Health")
   .AllowAnonymous();

app.Run();
