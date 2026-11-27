using FormForge.RazorCrud.Data;
using FormForge.RazorCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Pages.Forms;

// UPDATE – rename form and change settings (UC-03, UC-04)
public class EditModel(FormForgeContext db) : PageModel
{
    [BindProperty]
    public Form Form { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var form = await db.Forms.FirstOrDefaultAsync(f => f.Id == id);
        if (form is null) return NotFound();
        Form = form;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        Form.Name = Form.Name.Trim();
        Form.AllowedDomain = Form.AllowedDomain?.Trim().ToLowerInvariant();
        db.Attach(Form).State = EntityState.Modified;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await db.Forms.AnyAsync(f => f.Id == Form.Id)) return NotFound();
            throw;
        }

        TempData["Message"] = $"Form \"{Form.Name}\" updated.";
        return RedirectToPage("./Index");
    }
}
