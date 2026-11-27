using FormForge.Web.Models;
using FormForge.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FormForge.Web.Pages.Forms;

public class IndexModel : PageModel
{
    private readonly IFormRepository _repo;
    public IndexModel(IFormRepository repo) => _repo = repo;

    public IEnumerable<Form> Forms { get; private set; } = [];

    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [TempData] public string? Message { get; set; }

    public async Task OnGetAsync() =>
        Forms = string.IsNullOrWhiteSpace(Search)
            ? await _repo.GetAllAsync()
            : await _repo.SearchByNameAsync(Search.Trim());
}
