using System.Security.Cryptography;
using FormForge.Api.Data;
using FormForge.Api.Dtos;
using FormForge.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Api.Controllers;

/// <summary>UC-03 Create and manage forms (FR-10), UC-04 Configure settings (FR-11).</summary>
[Route("api/forms")]
[Tags("3. Forms")]
public class FormsController(AppDbContext db) : OwnerControllerBase(db)
{
    /// <summary>List the signed-in owner's forms only (FR-12).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<FormResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var forms = await Db.Forms
            .Where(f => f.OwnerId == OwnerId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new { Form = f, Count = f.Submissions.Count })
            .ToListAsync(ct);

        return Ok(forms.Select(x => ToResponse(x.Form, x.Count)).ToList());
    }

    /// <summary>Get one form with its public endpoint URL.</summary>
    /// <response code="404">Form not found or owned by another user.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(FormResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id, CancellationToken ct)
    {
        var form = await FindOwnedFormAsync(id, ct);
        if (form is null) return NotFound(new ErrorResponse("Form not found."));

        var count = await Db.Submissions.CountAsync(s => s.FormId == id, ct);
        return Ok(ToResponse(form, count));
    }

    /// <summary>Create a form. The response contains its unique id and endpoint URL.</summary>
    /// <response code="201">Form created.</response>
    /// <response code="400">Empty name.</response>
    [HttpPost]
    [ProducesResponseType(typeof(FormResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateFormRequest req, CancellationToken ct)
    {
        var form = new Form
        {
            Id = await NewUniqueFormIdAsync(ct),
            OwnerId = OwnerId,
            Name = req.Name.Trim()
        };

        Db.Forms.Add(form);
        await Db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = form.Id }, ToResponse(form, 0));
    }

    /// <summary>Rename a form.</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(FormResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Rename(string id, RenameFormRequest req, CancellationToken ct)
    {
        var form = await FindOwnedFormAsync(id, ct);
        if (form is null) return NotFound(new ErrorResponse("Form not found."));

        form.Name = req.Name.Trim();
        await Db.SaveChangesAsync(ct);

        var count = await Db.Submissions.CountAsync(s => s.FormId == id, ct);
        return Ok(ToResponse(form, count));
    }

    /// <summary>Set notification email, allowed domain and the reCAPTCHA option (UC-04).</summary>
    /// <response code="400">Invalid email or domain.</response>
    [HttpPut("{id}/settings")]
    [ProducesResponseType(typeof(FormResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSettings(string id, FormSettingsRequest req, CancellationToken ct)
    {
        var form = await FindOwnedFormAsync(id, ct);
        if (form is null) return NotFound(new ErrorResponse("Form not found."));

        form.NotificationEmail = string.IsNullOrWhiteSpace(req.NotificationEmail) ? null : req.NotificationEmail.Trim();
        form.AllowedDomain = string.IsNullOrWhiteSpace(req.AllowedDomain) ? null : req.AllowedDomain.Trim().ToLowerInvariant();
        form.RecaptchaEnabled = req.RecaptchaEnabled;
        await Db.SaveChangesAsync(ct);

        var count = await Db.Submissions.CountAsync(s => s.FormId == id, ct);
        return Ok(ToResponse(form, count));
    }

    /// <summary>Delete a form together with its submissions and webhooks.</summary>
    /// <response code="204">Deleted.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        var form = await FindOwnedFormAsync(id, ct);
        if (form is null) return NotFound(new ErrorResponse("Form not found."));

        Db.Forms.Remove(form); // cascade deletes submissions, webhooks, webhook logs
        await Db.SaveChangesAsync(ct);
        return NoContent();
    }

    private FormResponse ToResponse(Form f, int count) =>
        new(f.Id, f.Name, EndpointUrl(f.Id), f.NotificationEmail, f.AllowedDomain, f.RecaptchaEnabled, count, f.CreatedAt);

    private async Task<string> NewUniqueFormIdAsync(CancellationToken ct)
    {
        string id;
        do
        {
            id = Convert.ToHexString(RandomNumberGenerator.GetBytes(6)).ToLowerInvariant(); // 12 chars
        } while (await Db.Forms.AnyAsync(f => f.Id == id, ct));
        return id;
    }
}
