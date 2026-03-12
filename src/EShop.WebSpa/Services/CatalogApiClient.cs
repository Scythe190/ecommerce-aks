using System.Net.Http.Json;
using EShop.Contracts.DTOs;

namespace EShop.WebSpa.Services;

public class CatalogApiClient
{
    private readonly HttpClient _http;

    public CatalogApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<ProductListDto?> GetProductsAsync(string? categoryId = null, string? search = null)
    {
        var query = "/api/catalog/products";
        var queryParams = new List<string>();
        if (!string.IsNullOrEmpty(categoryId)) queryParams.Add($"categoryId={categoryId}");
        if (!string.IsNullOrEmpty(search)) queryParams.Add($"search={Uri.EscapeDataString(search)}");
        if (queryParams.Any()) query += "?" + string.Join("&", queryParams);
        return await _http.GetFromJsonAsync<ProductListDto>(query);
    }

    public async Task<ProductDto?> GetProductAsync(string id)
    {
        return await _http.GetFromJsonAsync<ProductDto>($"/api/catalog/products/{id}");
    }

    public async Task<List<CategoryInfo>?> GetCategoriesAsync()
    {
        return await _http.GetFromJsonAsync<List<CategoryInfo>>("/api/catalog/categories");
    }

    public async Task SeedAsync()
    {
        await _http.PostAsync("/api/catalog/seed", null);
    }
}

public record CategoryInfo(string Id, string Name, string Description);
