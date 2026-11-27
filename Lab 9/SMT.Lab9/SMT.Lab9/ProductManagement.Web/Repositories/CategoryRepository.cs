using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;
using ProductManagement.Web.Models;

namespace ProductManagement.Web.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _db;
    public CategoryRepository(AppDbContext db) => _db = db;

    public async Task<List<Category>> GetAllAsync() =>
        await _db.Categories.AsNoTracking().Include(c => c.Products).OrderBy(c => c.Name).ToListAsync();

    public async Task<Category?> GetByIdAsync(int id) =>
        await _db.Categories.AsNoTracking().Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);

    public async Task AddAsync(Category category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _db.Categories.Update(category);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c is null) return;
        _db.Categories.Remove(c);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> HasProductsAsync(int id) =>
        await _db.Products.AnyAsync(p => p.CategoryId == id);
}
