using FormForge.RazorCrud.Data;
using FormForge.RazorCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Pages.Forms;

// READ (single) – UC-05
public class DetailsModel(FormForgeContext db) : PageModel
{
    public Form Form { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var form = await db.Forms.Include(f => f.Submissions).AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
        if (form is null) return NotFound();
        Form = form;
        return Page();
    }
}
