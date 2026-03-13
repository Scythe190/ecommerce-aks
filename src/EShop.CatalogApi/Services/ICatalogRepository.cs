using EShop.CatalogApi.Models;

namespace EShop.CatalogApi.Services;

public interface ICatalogRepository
{
    Task<List<Product>> GetProductsAsync(string? categoryId = null, string? search = null);
    Task<Product?> GetProductByIdAsync(string id, string categoryId);
    Task<Product?> GetProductByIdAsync(string id);
    Task<Product> CreateProductAsync(Product product);
    Task<Product> UpdateProductAsync(Product product);
    Task<List<Category>> GetCategoriesAsync();
    Task<Category> CreateCategoryAsync(Category category);
}
