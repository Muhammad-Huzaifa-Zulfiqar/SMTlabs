using FormForge.RazorCrud.Data;
using FormForge.RazorCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Pages.Submissions;

// DELETE
public class DeleteModel(FormForgeContext db) : PageModel
{
    [BindProperty]
    public Submission Submission { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await db.Submissions.Include(x => x.Form).FirstOrDefaultAsync(x => x.Id == id);
        if (s is null) return NotFound();
        Submission = s;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var s = await db.Submissions.FindAsync(id);
        if (s is not null)
        {
            db.Submissions.Remove(s);
            await db.SaveChangesAsync();
            TempData["Message"] = "Submission deleted.";
        }
        return RedirectToPage("./Index");
    }
}
