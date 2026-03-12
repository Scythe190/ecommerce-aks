using Microsoft.EntityFrameworkCore;
using EShop.InventoryApi.Data;
using EShop.InventoryApi.Models;
using EShop.Contracts.DTOs;

namespace EShop.InventoryApi.Endpoints;

public static class InventoryEndpoints
{
    public static void MapInventoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/inventory");

        group.MapGet("/{productId:guid}", async (InventoryDbContext db, Guid productId) =>
        {
            var item = await db.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);
            if (item is null) return Results.NotFound();
            return Results.Ok(new InventoryDto(item.ProductId, item.QuantityAvailable, item.QuantityReserved, item.LastUpdated));
        });

        group.MapPost("/{productId:guid}", async (InventoryDbContext db, Guid productId, SetStockDto dto) =>
        {
            var item = await db.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);
            if (item is null)
            {
                item = new InventoryItem { ProductId = productId, QuantityAvailable = dto.Quantity };
                db.InventoryItems.Add(item);
            }
            else
            {
                item.QuantityAvailable = dto.Quantity;
                item.LastUpdated = DateTime.UtcNow;
            }
            await db.SaveChangesAsync();
            return Results.Ok(new InventoryDto(item.ProductId, item.QuantityAvailable, item.QuantityReserved, item.LastUpdated));
        });

        group.MapPost("/reserve", async (InventoryDbContext db, ReserveStockDto dto) =>
        {
            foreach (var reserveItem in dto.Items)
            {
                var item = await db.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == reserveItem.ProductId);
                if (item is null || item.QuantityAvailable < reserveItem.Quantity)
                    return Results.BadRequest($"Insufficient stock for product {reserveItem.ProductId}");

                item.QuantityAvailable -= reserveItem.Quantity;
                item.QuantityReserved += reserveItem.Quantity;
                item.LastUpdated = DateTime.UtcNow;
            }
            await db.SaveChangesAsync();
            return Results.Ok(new { Reserved = true, OrderId = dto.OrderId });
        });
    }
}
