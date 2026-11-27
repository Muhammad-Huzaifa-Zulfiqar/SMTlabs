using FormForge.RazorCrud.Data;
using FormForge.RazorCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Pages.Submissions;

// CREATE – UC-01
public class CreateModel(FormForgeContext db) : PageModel
{
    [BindProperty]
    public Submission Submission { get; set; } = new();

    public SelectList? FormOptions { get; set; }

    public async Task<IActionResult> OnGetAsync(int? formId)
    {
        if (formId.HasValue) Submission.FormId = formId.Value;
        await LoadFormsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var form = await db.Forms.FindAsync(Submission.FormId);
        if (form is null)
            ModelState.AddModelError("Submission.FormId", "Form not found.");          // FR-2
        else if (!form.IsActive)
            ModelState.AddModelError("Submission.FormId", "This form is not active.");

        if (!ModelState.IsValid)
        {
            await LoadFormsAsync();
            return Page();
        }

        Submission.SubmittedAt = DateTime.Now;
        db.Submissions.Add(Submission);
        await db.SaveChangesAsync();

        TempData["Message"] = "Submission saved.";
        return RedirectToPage("./Index", new { formId = Submission.FormId });
    }

    private async Task LoadFormsAsync() =>
        FormOptions = new SelectList(await db.Forms.OrderBy(f => f.Name).ToListAsync(), "Id", "Name", Submission.FormId);
}
