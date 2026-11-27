using FormForge.Web.Models;
using FormForge.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FormForge.Web.Pages.Forms;

public class CreateModel : PageModel
{
    private readonly IFormRepository _repo;
    public CreateModel(IFormRepository repo) => _repo = repo;

    [BindProperty] public Form Form { get; set; } = new();
    [TempData] public string? Message { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        Form.Id = Guid.NewGuid();
        Form.CreatedAt = DateTime.UtcNow;
        await _repo.AddAsync(Form);
        Message = $"Form \"{Form.Name}\" created.";
        return RedirectToPage("Index");
    }
}
