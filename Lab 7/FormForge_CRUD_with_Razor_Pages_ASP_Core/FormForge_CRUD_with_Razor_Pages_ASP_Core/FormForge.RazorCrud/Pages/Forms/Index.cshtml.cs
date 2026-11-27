using FormForge.RazorCrud.Data;
using FormForge.RazorCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FormForge.RazorCrud.Pages.Forms;

// READ (list) – UC-03
public class IndexModel(FormForgeContext db) : PageModel
{
    public IList<Form> Forms { get; set; } = new List<Form>();

    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    public async Task OnGetAsync()
    {
        var query = db.Forms.Include(f => f.Submissions).AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchString))
            query = query.Where(f => f.Name.Contains(SearchString));

        if (Status == "active") query = query.Where(f => f.IsActive);
        else if (Status == "inactive") query = query.Where(f => !f.IsActive);

        Forms = await query.OrderByDescending(f => f.CreatedAt).ToListAsync();
    }
}
