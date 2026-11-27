using FormForge.Web.Models;
using FormForge.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FormForge.Web.Pages.Forms;

public class DeleteModel : PageModel
{
    private readonly IFormRepository _repo;
    public DeleteModel(IFormRepository repo) => _repo = repo;

    public Form Form { get; private set; } = default!;
    [TempData] public string? Message { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var form = await _repo.GetByIdAsync(id);
        if (form is null) return NotFound();
        Form = form;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        await _repo.DeleteAsync(id);
        Message = "Form deleted.";
        return RedirectToPage("Index");
    }
}
