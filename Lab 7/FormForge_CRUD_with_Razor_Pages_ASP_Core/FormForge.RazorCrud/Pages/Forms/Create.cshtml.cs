using FormForge.RazorCrud.Data;
using FormForge.RazorCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FormForge.RazorCrud.Pages.Forms;

// CREATE – UC-03
public class CreateModel(FormForgeContext db) : PageModel
{
    [BindProperty]
    public Form Form { get; set; } = new();

    public IActionResult OnGet() => Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        Form.Name = Form.Name.Trim();
        Form.AllowedDomain = Form.AllowedDomain?.Trim().ToLowerInvariant();
        Form.CreatedAt = DateTime.Now;

        db.Forms.Add(Form);
        await db.SaveChangesAsync();

        TempData["Message"] = $"Form \"{Form.Name}\" created.";
        return RedirectToPage("./Index");
    }
}
