using FormForge.RazorCrud.Data;
using FormForge.RazorCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Pages.Forms;

// DELETE – removes the form and (cascade) its submissions (UC-03)
public class DeleteModel(FormForgeContext db) : PageModel
{
    [BindProperty]
    public Form Form { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var form = await db.Forms.Include(f => f.Submissions).FirstOrDefaultAsync(f => f.Id == id);
        if (form is null) return NotFound();
        Form = form;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var form = await db.Forms.FindAsync(id);
        if (form is not null)
        {
            db.Forms.Remove(form);
            await db.SaveChangesAsync();
            TempData["Message"] = $"Form \"{form.Name}\" deleted.";
        }
        return RedirectToPage("./Index");
    }
}
