using Microsoft.AspNetCore.Mvc;
using ProductManagement.Web.Models;
using ProductManagement.Web.Repositories;

namespace ProductManagement.Web.Controllers;

public class CategoriesController : Controller
{
    private readonly ICategoryRepository _categories;
    public CategoriesController(ICategoryRepository categories) => _categories = categories;

    public async Task<IActionResult> Index() => View(await _categories.GetAllAsync());

    public IActionResult Create() => View(new Category());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description")] Category category)
    {
        if (!ModelState.IsValid) return View(category);
        await _categories.AddAsync(category);
        TempData["Success"] = $"Category \"{category.Name}\" created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var c = await _categories.GetByIdAsync(id);
        return c is null ? NotFound() : View(c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] Category category)
    {
        if (id != category.Id) return BadRequest();
        if (!ModelState.IsValid) return View(category);
        if (await _categories.GetByIdAsync(id) is null) return NotFound();
        await _categories.UpdateAsync(category);
        TempData["Success"] = $"Category \"{category.Name}\" updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var c = await _categories.GetByIdAsync(id);
        return c is null ? NotFound() : View(c);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _categories.HasProductsAsync(id))
        {
            TempData["Error"] = "This category still has products. Move or delete them first.";
            return RedirectToAction(nameof(Index));
        }
        await _categories.DeleteAsync(id);
        TempData["Success"] = "Category deleted.";
        return RedirectToAction(nameof(Index));
    }
}
