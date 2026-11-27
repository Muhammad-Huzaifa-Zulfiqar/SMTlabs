using FormForge.RazorCrud.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Pages;

public class IndexModel(FormForgeContext db) : PageModel
{
    public int FormCount { get; private set; }
    public int ActiveCount { get; private set; }
    public int SubmissionCount { get; private set; }
    public int SpamCount { get; private set; }

    public async Task OnGetAsync()
    {
        FormCount = await db.Forms.CountAsync();
        ActiveCount = await db.Forms.CountAsync(f => f.IsActive);
        SubmissionCount = await db.Submissions.CountAsync();
        SpamCount = await db.Submissions.CountAsync(s => s.IsSpam);
    }
}
