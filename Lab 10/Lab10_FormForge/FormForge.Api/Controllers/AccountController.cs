using FormForge.Api.Data;
using FormForge.Api.Dtos;
using FormForge.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Api.Controllers;

/// <summary>Account, plan and quota (NFR-12, UC-09).</summary>
[Route("api/account")]
[Tags("2. Account & Plan")]
public class AccountController(AppDbContext db) : OwnerControllerBase(db)
{
    /// <summary>Get the signed-in owner's plan, monthly quota and usage this month.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var user = await Db.Users.FirstOrDefaultAsync(u => u.Id == OwnerId, ct);
        if (user is null) return Unauthorized();
        return Ok(await ToResponse(user, ct));
    }

    /// <summary>
    /// Upgrade to the Paid plan (quota 1,000/month).
    /// Lab simulation of UC-09: in production this happens after a verified Stripe event.
    /// </summary>
    [HttpPost("upgrade")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Upgrade(CancellationToken ct)
    {
        var user = await Db.Users.FirstOrDefaultAsync(u => u.Id == OwnerId, ct);
        if (user is null) return Unauthorized();
        if (user.Plan == PlanNames.Paid) return Conflict(new ErrorResponse("You are already on the Paid plan."));

        user.Plan = PlanNames.Paid;
        user.MonthlyQuota = PlanNames.PaidQuota;
        await Db.SaveChangesAsync(ct);
        return Ok(await ToResponse(user, ct));
    }

    private async Task<AccountResponse> ToResponse(AppUser user, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var used = await Db.Submissions.CountAsync(
            s => !s.IsSpam && s.Form!.OwnerId == user.Id && s.CreatedAt >= monthStart, ct);
        return new AccountResponse(user.Id, user.Email, user.Plan, user.MonthlyQuota, used, user.CreatedAt);
    }
}
