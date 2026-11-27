using ProductManagement.Web.Models;

namespace ProductManagement.Web.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(string? search = null, int? categoryId = null);
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}
