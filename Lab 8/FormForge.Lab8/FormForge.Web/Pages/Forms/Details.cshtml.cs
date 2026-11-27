using FormForge.Web.Models;
using FormForge.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FormForge.Web.Pages.Forms;

public class DetailsModel : PageModel
{
    private readonly IFormRepository _repo;
    public DetailsModel(IFormRepository repo) => _repo = repo;

    public Form Form { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var form = await _repo.GetByIdAsync(id);
        if (form is null) return NotFound();
        Form = form;
        return Page();
    }
}
