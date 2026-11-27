using FormForge.RazorCrud.Data;
using FormForge.RazorCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Pages.Submissions;

// READ (list) – newest first, spam clearly marked (UC-05)
public class IndexModel(FormForgeContext db) : PageModel
{
    public IList<Submission> Submissions { get; set; } = new List<Submission>();
    public SelectList? FormOptions { get; set; }

    [BindProperty(SupportsGet = true)] public int? FormId { get; set; }
    [BindProperty(SupportsGet = true)] public string? SearchString { get; set; }
    [BindProperty(SupportsGet = true)] public bool HideSpam { get; set; }

    public async Task OnGetAsync()
    {
        FormOptions = new SelectList(await db.Forms.OrderBy(f => f.Name).ToListAsync(), "Id", "Name", FormId);

        var query = db.Submissions.Include(s => s.Form).AsQueryable();
        if (FormId.HasValue) query = query.Where(s => s.FormId == FormId);
        if (HideSpam) query = query.Where(s => !s.IsSpam);
        if (!string.IsNullOrWhiteSpace(SearchString))
            query = query.Where(s => s.SenderName.Contains(SearchString)
                                  || s.SenderEmail.Contains(SearchString)
                                  || s.Message.Contains(SearchString));

        Submissions = await query.OrderByDescending(s => s.SubmittedAt).ToListAsync();
    }
}
