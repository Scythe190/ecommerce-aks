using System.Collections.Concurrent;
using EShop.CatalogApi.Models;

namespace EShop.CatalogApi.Services;

public class InMemoryCatalogRepository : ICatalogRepository
{
    private readonly ConcurrentDictionary<string, Product> _products = new();
    private readonly ConcurrentDictionary<string, Category> _categories = new();

    public Task<List<Product>> GetProductsAsync(string? categoryId = null, string? search = null)
    {
        var query = _products.Values.AsEnumerable();

        if (!string.IsNullOrEmpty(categoryId))
            query = query.Where(p => p.CategoryId == categoryId);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(query.ToList());
    }

    public Task<Product?> GetProductByIdAsync(string id, string categoryId)
    {
        _products.TryGetValue(id, out var product);
        if (product is not null && product.CategoryId != categoryId)
            product = null;
        return Task.FromResult(product);
    }

    public Task<Product?> GetProductByIdAsync(string id)
    {
        _products.TryGetValue(id, out var product);
        return Task.FromResult(product);
    }

    public Task<Product> CreateProductAsync(Product product)
    {
        _products[product.Id] = product;
        return Task.FromResult(product);
    }

    public Task<Product> UpdateProductAsync(Product product)
    {
        _products[product.Id] = product;
        return Task.FromResult(product);
    }

    public Task<List<Category>> GetCategoriesAsync()
    {
        return Task.FromResult(_categories.Values.ToList());
    }

    public Task<Category> CreateCategoryAsync(Category category)
    {
        _categories[category.Id] = category;
        return Task.FromResult(category);
    }
}
