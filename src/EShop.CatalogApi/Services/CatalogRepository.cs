using Microsoft.Azure.Cosmos;
using EShop.CatalogApi.Models;

namespace EShop.CatalogApi.Services;

public class CatalogRepository : ICatalogRepository
{
    private readonly Container _productsContainer;
    private readonly Container _categoriesContainer;

    public CatalogRepository(CosmosClient cosmosClient, IConfiguration config)
    {
        var database = cosmosClient.GetDatabase(config["CosmosDb:DatabaseName"] ?? "eshop-catalog");
        _productsContainer = database.GetContainer("products");
        _categoriesContainer = database.GetContainer("categories");
    }

    public async Task<List<Product>> GetProductsAsync(string? categoryId = null, string? search = null)
    {
        var queryText = "SELECT * FROM c WHERE 1=1";
        if (!string.IsNullOrEmpty(categoryId))
            queryText += $" AND c.categoryId = '{categoryId}'";
        if (!string.IsNullOrEmpty(search))
            queryText += $" AND CONTAINS(LOWER(c.name), LOWER('{search}'))";

        var query = _productsContainer.GetItemQueryIterator<Product>(new QueryDefinition(queryText));
        var results = new List<Product>();
        while (query.HasMoreResults)
        {
            var response = await query.ReadNextAsync();
            results.AddRange(response);
        }
        return results;
    }

    public async Task<Product?> GetProductByIdAsync(string id, string categoryId)
    {
        try
        {
            var response = await _productsContainer.ReadItemAsync<Product>(id, new PartitionKey(categoryId));
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<Product?> GetProductByIdAsync(string id)
    {
        var query = _productsContainer.GetItemQueryIterator<Product>(
            new QueryDefinition("SELECT * FROM c WHERE c.id = @id").WithParameter("@id", id));
        while (query.HasMoreResults)
        {
            var response = await query.ReadNextAsync();
            if (response.Any()) return response.First();
        }
        return null;
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        var response = await _productsContainer.CreateItemAsync(product, new PartitionKey(product.CategoryId));
        return response.Resource;
    }

    public async Task<Product> UpdateProductAsync(Product product)
    {
        var response = await _productsContainer.ReplaceItemAsync(product, product.Id, new PartitionKey(product.CategoryId));
        return response.Resource;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        var query = _categoriesContainer.GetItemQueryIterator<Category>("SELECT * FROM c");
        var results = new List<Category>();
        while (query.HasMoreResults)
        {
            var response = await query.ReadNextAsync();
            results.AddRange(response);
        }
        return results;
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
        var response = await _categoriesContainer.CreateItemAsync(category, new PartitionKey(category.Id));
        return response.Resource;
    }
}
