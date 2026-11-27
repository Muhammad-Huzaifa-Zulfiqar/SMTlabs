using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductManagement.Web.Models;
using ProductManagement.Web.Models.ViewModels;
using ProductManagement.Web.Repositories;

namespace ProductManagement.Web.Controllers;

public class ProductsController : Controller
{
    private const int PageSize = 5;
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;

    public ProductsController(IProductRepository products, ICategoryRepository categories)
    {
        _products = products;
        _categories = categories;
    }

    // GET: /Products?search=&categoryId=&sort=&page=
    public async Task<IActionResult> Index(string? search, int? categoryId, string sort = "name", int page = 1)
    {
        var items = await _products.GetAllAsync(search, categoryId);

        IEnumerable<Product> sorted = sort switch
        {
            "name_desc"  => items.OrderByDescending(p => p.Name),
            "price"      => items.OrderBy(p => p.Price),
            "price_desc" => items.OrderByDescending(p => p.Price),
            "qty"        => items.OrderBy(p => p.Quantity),
            "newest"     => items.OrderByDescending(p => p.CreatedAt),
            _            => items.OrderBy(p => p.Name)
        };
        var ordered = sorted.ToList();

        int totalPages = Math.Max(1, (int)Math.Ceiling(ordered.Count / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        var vm = new ProductListViewModel
        {
            Products = ordered.Skip((page - 1) * PageSize).Take(PageSize).ToList(),
            Search = search,
            CategoryId = categoryId,
            Sort = sort,
            Page = page,
            TotalPages = totalPages,
            TotalItems = ordered.Count,
            TotalStockValue = ordered.Sum(p => p.Price * p.Quantity),
            Categories = new SelectList(await _categories.GetAllAsync(), "Id", "Name", categoryId)
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _products.GetByIdAsync(id);
        return product is null ? NotFound() : View(product);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new Product());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Price,Quantity,CategoryId")] Product product)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(product.CategoryId);
            return View(product);
        }
        product.CreatedAt = DateTime.UtcNow;
        await _products.AddAsync(product);
        TempData["Success"] = $"Product \"{product.Name}\" created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _products.GetByIdAsync(id);
        if (product is null) return NotFound();
        await LoadCategoriesAsync(product.CategoryId);
        return View(product);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,Quantity,CategoryId")] Product product)
    {
        if (id != product.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(product.CategoryId);
            return View(product);
        }
        var existing = await _products.GetByIdAsync(id);
        if (existing is null) return NotFound();

        product.CreatedAt = existing.CreatedAt;   // keep original creation date
        await _products.UpdateAsync(product);
        TempData["Success"] = $"Product \"{product.Name}\" updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await _products.GetByIdAsync(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _products.DeleteAsync(id);
        TempData["Success"] = "Product deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(int? selected = null) =>
        ViewBag.Categories = new SelectList(await _categories.GetAllAsync(), "Id", "Name", selected);
}
