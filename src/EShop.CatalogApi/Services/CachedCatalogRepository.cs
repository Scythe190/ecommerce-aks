using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using EShop.CatalogApi.Models;

namespace EShop.CatalogApi.Services;

public class CachedCatalogRepository
{
    private readonly ICatalogRepository _inner;
    private readonly IDistributedCache _cache;
    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public CachedCatalogRepository(ICatalogRepository inner, IDistributedCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<List<Product>> GetProductsAsync(string? categoryId = null, string? search = null)
    {
        var cacheKey = $"products:{categoryId ?? "all"}:{search ?? "none"}";
        var cached = await _cache.GetStringAsync(cacheKey);
        if (cached is not null)
            return JsonSerializer.Deserialize<List<Product>>(cached)!;

        var products = await _inner.GetProductsAsync(categoryId, search);
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(products), CacheOptions);
        return products;
    }

    public async Task<Product?> GetProductByIdAsync(string id)
    {
        var cacheKey = $"product:{id}";
        var cached = await _cache.GetStringAsync(cacheKey);
        if (cached is not null)
            return JsonSerializer.Deserialize<Product>(cached);

        var product = await _inner.GetProductByIdAsync(id);
        if (product is not null)
            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(product), CacheOptions);
        return product;
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        var result = await _inner.CreateProductAsync(product);
        await InvalidateCacheAsync();
        return result;
    }

    public async Task<Product> UpdateProductAsync(Product product)
    {
        var result = await _inner.UpdateProductAsync(product);
        await InvalidateCacheAsync();
        await _cache.RemoveAsync($"product:{product.Id}");
        return result;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        var cacheKey = "categories:all";
        var cached = await _cache.GetStringAsync(cacheKey);
        if (cached is not null)
            return JsonSerializer.Deserialize<List<Category>>(cached)!;

        var categories = await _inner.GetCategoriesAsync();
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(categories), CacheOptions);
        return categories;
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
        var result = await _inner.CreateCategoryAsync(category);
        await _cache.RemoveAsync("categories:all");
        return result;
    }

    private async Task InvalidateCacheAsync()
    {
        // Simple approach: remove known keys. In production, use a more sophisticated strategy.
        await _cache.RemoveAsync("products:all:none");
    }
}
