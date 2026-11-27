using FormForge.Api.Data;
using FormForge.Api.Dtos;
using FormForge.Api.Models;
using FormForge.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Api.Controllers;

/// <summary>UC-02 Register and sign in (FR-9).</summary>
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
[Produces("application/json")]
[Tags("1. Auth")]
public class AuthController(AppDbContext db, IPasswordHasher<AppUser> hasher, JwtTokenService tokens) : ControllerBase
{
    /// <summary>Register a new Form Owner. A Free plan (50 submissions/month) is created.</summary>
    /// <response code="201">Account created; a JWT token is returned.</response>
    /// <response code="400">Invalid email or password too short.</response>
    /// <response code="409">Email is already registered.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest req, CancellationToken ct)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email, ct))
            return Conflict(new ErrorResponse("An account with this email already exists."));

        var user = new AppUser { Email = email, Plan = PlanNames.Free, MonthlyQuota = PlanNames.FreeQuota };
        user.PasswordHash = hasher.HashPassword(user, req.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        var (token, expires) = tokens.Create(user);
        return StatusCode(StatusCodes.Status201Created,
            new AuthResponse(user.Id, user.Email, user.Plan, token, expires));
    }

    /// <summary>Sign in and get a JWT token. Copy the token into the Swagger "Authorize" button.</summary>
    /// <response code="200">Signed in.</response>
    /// <response code="401">Wrong email or password.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest req, CancellationToken ct)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is null ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password) == PasswordVerificationResult.Failed)
            return Unauthorized(new ErrorResponse("Invalid email or password."));

        var (token, expires) = tokens.Create(user);
        return Ok(new AuthResponse(user.Id, user.Email, user.Plan, token, expires));
    }
}
