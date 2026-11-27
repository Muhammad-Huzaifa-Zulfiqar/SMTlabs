using System.Security.Claims;
using FormForge.Api.Data;
using FormForge.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Api.Controllers;

/// <summary>
/// Base for all signed-in owner endpoints.
/// FR-12 / NFR-6: every query is filtered by the signed-in owner's id,
/// so another owner's form id simply returns 404 Not Found.
/// </summary>
[ApiController]
[Authorize]
[Produces("application/json")]
public abstract class OwnerControllerBase(AppDbContext db) : ControllerBase
{
    protected AppDbContext Db { get; } = db;

    protected int OwnerId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? throw new UnauthorizedAccessException("Missing user id claim."));

    protected Task<Form?> FindOwnedFormAsync(string formId, CancellationToken ct) =>
        Db.Forms.FirstOrDefaultAsync(f => f.Id == formId && f.OwnerId == OwnerId, ct);

    protected string EndpointUrl(string formId) => $"{Request.Scheme}://{Request.Host}/f/{formId}";
}
