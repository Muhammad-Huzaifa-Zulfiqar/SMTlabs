using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;
using ProductManagement.Web.Models;

namespace ProductManagement.Web.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;
    public ProductRepository(AppDbContext db) => _db = db;

    public async Task<List<Product>> GetAllAsync(string? search = null, int? categoryId = null)
    {
        IQueryable<Product> q = _db.Products.AsNoTracking().Include(p => p.Category);

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(p => EF.Functions.Like(p.Name, "%" + search.Trim() + "%"));
        if (categoryId.HasValue)
            q = q.Where(p => p.CategoryId == categoryId.Value);

        return await q.ToListAsync();   // sorting/paging happens in memory (SQLite decimal limits)
    }

    public async Task<Product?> GetByIdAsync(int id) =>
        await _db.Products.AsNoTracking().Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

    public async Task AddAsync(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _db.Products.Update(product);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p is null) return;
        _db.Products.Remove(p);
        await _db.SaveChangesAsync();
    }
}
