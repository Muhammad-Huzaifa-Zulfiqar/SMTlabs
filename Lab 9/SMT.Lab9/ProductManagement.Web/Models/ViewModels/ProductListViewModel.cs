using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProductManagement.Web.Models.ViewModels;

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string Sort { get; set; } = "name";
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalItems { get; set; }
    public decimal TotalStockValue { get; set; }
    public SelectList Categories { get; set; } = default!;
}
