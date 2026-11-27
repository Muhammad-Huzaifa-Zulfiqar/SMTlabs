using FormForge.RazorCrud.Data;
using FormForge.RazorCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Pages.Submissions;

// READ (single)
public class DetailsModel(FormForgeContext db) : PageModel
{
    public Submission Submission { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await db.Submissions.Include(x => x.Form).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (s is null) return NotFound();
        Submission = s;
        return Page();
    }
}
