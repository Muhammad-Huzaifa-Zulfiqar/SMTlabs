using FormForge.Web.Models;
using FormForge.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FormForge.Web.Pages.Forms;

public class EditModel : PageModel
{
    private readonly IFormRepository _repo;
    public EditModel(IFormRepository repo) => _repo = repo;

    [BindProperty] public Form Form { get; set; } = default!;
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
        if (!ModelState.IsValid) return Page();
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return NotFound();

        Form.Id = id;                         // never trust the posted id
        Form.CreatedAt = existing.CreatedAt;  // keep original creation date
        await _repo.UpdateAsync(Form);
        Message = $"Form \"{Form.Name}\" updated.";
        return RedirectToPage("Index");
    }
}
