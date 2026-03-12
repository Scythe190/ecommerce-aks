using EShop.CatalogApi.Models;
using EShop.CatalogApi.Services;
using EShop.Contracts.DTOs;

namespace EShop.CatalogApi.Endpoints;

public static class CatalogEndpoints
{
    public static void MapCatalogEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/catalog");

        group.MapGet("/products", async (CachedCatalogRepository repo, string? categoryId, string? search) =>
        {
            var products = await repo.GetProductsAsync(categoryId, search);
            var dtos = products.Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.ImageUrl, p.CategoryId, p.CategoryName, p.StockQuantity)).ToList();
            return Results.Ok(new ProductListDto(dtos, dtos.Count));
        });

        group.MapGet("/products/{id}", async (CachedCatalogRepository repo, string id) =>
        {
            var product = await repo.GetProductByIdAsync(id);
            if (product is null) return Results.NotFound();
            return Results.Ok(new ProductDto(product.Id, product.Name, product.Description, product.Price, product.ImageUrl, product.CategoryId, product.CategoryName, product.StockQuantity));
        });

        group.MapPost("/products", async (CachedCatalogRepository repo, CreateProductDto dto) =>
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId
            };
            var created = await repo.CreateProductAsync(product);
            return Results.Created($"/api/catalog/products/{created.Id}", created);
        });

        group.MapPut("/products/{id}", async (CachedCatalogRepository repo, string id, CreateProductDto dto) =>
        {
            var existing = await repo.GetProductByIdAsync(id);
            if (existing is null) return Results.NotFound();
            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.Price = dto.Price;
            existing.ImageUrl = dto.ImageUrl;
            existing.CategoryId = dto.CategoryId;
            var updated = await repo.UpdateProductAsync(existing);
            return Results.Ok(updated);
        });

        group.MapGet("/categories", async (CachedCatalogRepository repo) =>
        {
            var categories = await repo.GetCategoriesAsync();
            return Results.Ok(categories);
        });

        group.MapPost("/seed", async (CachedCatalogRepository repo) =>
        {
            var categories = new List<Category>
            {
                new() { Id = "electronics", Name = "Electronics", Description = "Electronic devices and accessories" },
                new() { Id = "clothing", Name = "Clothing", Description = "Apparel and fashion" },
                new() { Id = "books", Name = "Books", Description = "Books and literature" },
                new() { Id = "home", Name = "Home & Garden", Description = "Home and garden products" }
            };

            foreach (var cat in categories)
            {
                try { await repo.CreateCategoryAsync(cat); } catch { }
            }

            var products = new List<Product>
            {
                new() { Name = "Wireless Headphones", Description = "Premium noise-canceling wireless headphones", Price = 199.99m, ImageUrl = "https://placehold.co/400x300?text=Headphones", CategoryId = "electronics", CategoryName = "Electronics", StockQuantity = 50 },
                new() { Name = "Smart Watch", Description = "Fitness tracking smart watch with GPS", Price = 299.99m, ImageUrl = "https://placehold.co/400x300?text=SmartWatch", CategoryId = "electronics", CategoryName = "Electronics", StockQuantity = 30 },
                new() { Name = "Laptop Stand", Description = "Ergonomic aluminum laptop stand", Price = 49.99m, ImageUrl = "https://placehold.co/400x300?text=LaptopStand", CategoryId = "electronics", CategoryName = "Electronics", StockQuantity = 100 },
                new() { Name = "Cotton T-Shirt", Description = "Comfortable 100% cotton t-shirt", Price = 24.99m, ImageUrl = "https://placehold.co/400x300?text=TShirt", CategoryId = "clothing", CategoryName = "Clothing", StockQuantity = 200 },
                new() { Name = "Running Shoes", Description = "Lightweight running shoes with cushioning", Price = 129.99m, ImageUrl = "https://placehold.co/400x300?text=Shoes", CategoryId = "clothing", CategoryName = "Clothing", StockQuantity = 75 },
                new() { Name = "Denim Jacket", Description = "Classic denim jacket", Price = 89.99m, ImageUrl = "https://placehold.co/400x300?text=Jacket", CategoryId = "clothing", CategoryName = "Clothing", StockQuantity = 40 },
                new() { Name = "Cloud Architecture Patterns", Description = "Guide to cloud-native architecture", Price = 44.99m, ImageUrl = "https://placehold.co/400x300?text=CloudBook", CategoryId = "books", CategoryName = "Books", StockQuantity = 150 },
                new() { Name = "Kubernetes in Action", Description = "Comprehensive Kubernetes guide", Price = 54.99m, ImageUrl = "https://placehold.co/400x300?text=K8sBook", CategoryId = "books", CategoryName = "Books", StockQuantity = 120 },
                new() { Name = "Ceramic Planter Set", Description = "Set of 3 modern ceramic planters", Price = 34.99m, ImageUrl = "https://placehold.co/400x300?text=Planters", CategoryId = "home", CategoryName = "Home & Garden", StockQuantity = 60 },
                new() { Name = "LED Desk Lamp", Description = "Adjustable LED desk lamp with USB charging", Price = 39.99m, ImageUrl = "https://placehold.co/400x300?text=DeskLamp", CategoryId = "home", CategoryName = "Home & Garden", StockQuantity = 80 },
            };

            foreach (var product in products)
            {
                try { await repo.CreateProductAsync(product); } catch { }
            }

            return Results.Ok(new { CategoriesSeeded = categories.Count, ProductsSeeded = products.Count });
        });
    }
}
