using System.Text;
using System.Text.Json;
using FormForge.Api.Data;
using FormForge.Api.Dtos;
using FormForge.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Api.Controllers;

/// <summary>UC-05 View submissions (FR-12), UC-06 Export CSV (FR-13).</summary>
[Route("api/forms/{formId}/submissions")]
[Tags("5. Submissions (Owner)")]
public class SubmissionsController(AppDbContext db) : OwnerControllerBase(db)
{
    /// <summary>List a form's submissions, newest first. Spam is marked with isSpam = true.</summary>
    /// <param name="formId">Form id</param>
    /// <param name="includeSpam">Include spam rows (default true)</param>
    /// <param name="page">Page number starting at 1</param>
    /// <param name="pageSize">Rows per page (1 to 100)</param>
    /// <param name="ct"></param>
    [HttpGet]
    [ProducesResponseType(typeof(SubmissionListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(string formId, CancellationToken ct,
        [FromQuery] bool includeSpam = true, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (await FindOwnedFormAsync(formId, ct) is null) return NotFound(new ErrorResponse("Form not found."));

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = Db.Submissions.Where(s => s.FormId == formId);
        if (!includeSpam) query = query.Where(s => !s.IsSpam);

        var total = await query.CountAsync(ct);
        var rows = await query.OrderByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return Ok(new SubmissionListResponse(
            formId, total, page, pageSize,
            total == 0 ? "No submissions yet." : null,   // UC-05 empty state
            rows.Select(ToResponse).ToList()));
    }

    /// <summary>Get one submission.</summary>
    [HttpGet("{submissionId:long}")]
    [ProducesResponseType(typeof(SubmissionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string formId, long submissionId, CancellationToken ct)
    {
        if (await FindOwnedFormAsync(formId, ct) is null) return NotFound(new ErrorResponse("Form not found."));

        var s = await Db.Submissions.FirstOrDefaultAsync(x => x.Id == submissionId && x.FormId == formId, ct);
        return s is null ? NotFound(new ErrorResponse("Submission not found.")) : Ok(ToResponse(s));
    }

    /// <summary>Delete one submission.</summary>
    [HttpDelete("{submissionId:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string formId, long submissionId, CancellationToken ct)
    {
        if (await FindOwnedFormAsync(formId, ct) is null) return NotFound(new ErrorResponse("Form not found."));

        var s = await Db.Submissions.FirstOrDefaultAsync(x => x.Id == submissionId && x.FormId == formId, ct);
        if (s is null) return NotFound(new ErrorResponse("Submission not found."));

        Db.Submissions.Remove(s);
        await Db.SaveChangesAsync(ct);
        return NoContent();
    }

    /// <summary>Export all submissions as CSV, one column per field name (UC-06).
    /// With no submissions the file contains only the header row.</summary>
    [HttpGet("export")]
    [Produces("text/csv", "application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportCsv(string formId, CancellationToken ct)
    {
        var form = await FindOwnedFormAsync(formId, ct);
        if (form is null) return NotFound(new ErrorResponse("Form not found."));

        var rows = await Db.Submissions.Where(s => s.FormId == formId)
            .OrderByDescending(s => s.CreatedAt).ToListAsync(ct);

        var parsed = rows.Select(r => (Row: r, Data: Parse(r.DataJson))).ToList();
        var fieldNames = parsed.SelectMany(p => p.Data.Keys).Distinct().OrderBy(k => k).ToList();

        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", new[] { "id", "submitted_at", "is_spam" }.Concat(fieldNames).Select(Csv)));
        foreach (var (row, data) in parsed)
        {
            var cells = new List<string> { row.Id.ToString(), row.CreatedAt.ToString("u"), row.IsSpam ? "true" : "false" };
            cells.AddRange(fieldNames.Select(f => data.TryGetValue(f, out var v) ? v ?? "" : ""));
            sb.AppendLine(string.Join(",", cells.Select(Csv)));
        }

        var safeName = new string(form.Name.Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray());
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", $"{safeName}-submissions.csv");
    }

    private static SubmissionResponse ToResponse(Submission s) =>
        new(s.Id, s.FormId, s.IsSpam, Parse(s.DataJson), s.CreatedAt);

    private static Dictionary<string, string?> Parse(string json)
    {
        try { return JsonSerializer.Deserialize<Dictionary<string, string?>>(json) ?? new(); }
        catch (JsonException) { return new(); }
    }

    private static string Csv(string value)
    {
        // Protect against CSV/Excel formula injection
        if (value.Length > 0 && "=+-@".Contains(value[0])) value = "'" + value;
        return value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
    }
}
