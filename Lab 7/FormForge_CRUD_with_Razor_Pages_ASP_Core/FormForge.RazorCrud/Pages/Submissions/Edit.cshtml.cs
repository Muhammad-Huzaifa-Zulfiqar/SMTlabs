using FormForge.RazorCrud.Data;
using FormForge.RazorCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Pages.Submissions;

// UPDATE – e.g. owner marks a submission as spam / not spam
public class EditModel(FormForgeContext db) : PageModel
{
    [BindProperty]
    public Submission Submission { get; set; } = new();

    public SelectList? FormOptions { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var s = await db.Submissions.FirstOrDefaultAsync(x => x.Id == id);
        if (s is null) return NotFound();
        Submission = s;
        await LoadFormsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await db.Forms.AnyAsync(f => f.Id == Submission.FormId))
            ModelState.AddModelError("Submission.FormId", "Form not found.");

        if (!ModelState.IsValid)
        {
            await LoadFormsAsync();
            return Page();
        }

        db.Attach(Submission).State = EntityState.Modified;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await db.Submissions.AnyAsync(x => x.Id == Submission.Id)) return NotFound();
            throw;
        }

        TempData["Message"] = "Submission updated.";
        return RedirectToPage("./Index");
    }

    private async Task LoadFormsAsync() =>
        FormOptions = new SelectList(await db.Forms.OrderBy(f => f.Name).ToListAsync(), "Id", "Name", Submission.FormId);
}
