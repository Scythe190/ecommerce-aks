using EShop.OrderApi.Models;
using EShop.OrderApi.Services;
using EShop.Contracts.DTOs;

namespace EShop.OrderApi.Endpoints;

public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/orders");

        group.MapPost("/", async (OrderService orderService, CreateOrderDto dto) =>
        {
            var items = dto.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList();

            var order = await orderService.CreateOrderAsync(dto.CustomerEmail, items);
            return Results.Created($"/api/orders/{order.Id}", ToDto(order));
        });

        group.MapGet("/{id:guid}", async (OrderService orderService, Guid id) =>
        {
            var order = await orderService.GetOrderAsync(id);
            if (order is null) return Results.NotFound();
            return Results.Ok(ToDto(order));
        });

        group.MapGet("/", async (OrderService orderService, string? email) =>
        {
            if (string.IsNullOrEmpty(email)) return Results.BadRequest("Email parameter required");
            var orders = await orderService.GetOrdersByEmailAsync(email);
            return Results.Ok(orders.Select(ToDto));
        });

        group.MapPut("/{id:guid}/status", async (OrderService orderService, Guid id, string status) =>
        {
            if (!Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
                return Results.BadRequest("Invalid status");
            var order = await orderService.UpdateStatusAsync(id, orderStatus);
            if (order is null) return Results.NotFound();
            return Results.Ok(ToDto(order));
        });
    }

    private static OrderDto ToDto(Order order) => new(
        order.Id,
        order.CustomerEmail,
        order.Status.ToString(),
        order.TotalAmount,
        order.Items.Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity)).ToList(),
        order.CreatedAt);
}
