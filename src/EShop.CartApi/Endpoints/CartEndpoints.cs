using EShop.CartApi.Models;
using EShop.CartApi.Services;
using EShop.Contracts.DTOs;

namespace EShop.CartApi.Endpoints;

public static class CartEndpoints
{
    public static void MapCartEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/cart");

        group.MapGet("/{buyerId}", async (CartService cartService, string buyerId) =>
        {
            var cart = await cartService.GetCartAsync(buyerId);
            return Results.Ok(ToDto(cart));
        });

        group.MapPost("/{buyerId}/items", async (CartService cartService, string buyerId, AddCartItemDto dto) =>
        {
            var item = new CartItem
            {
                ProductId = dto.ProductId,
                ProductName = dto.ProductName,
                UnitPrice = dto.UnitPrice,
                Quantity = dto.Quantity
            };
            var cart = await cartService.AddItemAsync(buyerId, item);
            return Results.Ok(ToDto(cart));
        });

        group.MapPut("/{buyerId}/items/{productId}", async (CartService cartService, string buyerId, string productId, UpdateCartItemDto dto) =>
        {
            var cart = await cartService.UpdateItemAsync(buyerId, productId, dto.Quantity);
            return Results.Ok(ToDto(cart));
        });

        group.MapDelete("/{buyerId}/items/{productId}", async (CartService cartService, string buyerId, string productId) =>
        {
            var cart = await cartService.RemoveItemAsync(buyerId, productId);
            return Results.Ok(ToDto(cart));
        });

        group.MapDelete("/{buyerId}", async (CartService cartService, string buyerId) =>
        {
            await cartService.ClearCartAsync(buyerId);
            return Results.NoContent();
        });

        group.MapPost("/{buyerId}/checkout", async (CartService cartService, HttpClient httpClient, IConfiguration config, string buyerId, CheckoutDto dto) =>
        {
            var cart = await cartService.GetCartAsync(buyerId);
            if (!cart.Items.Any())
                return Results.BadRequest("Cart is empty");

            var orderApiUrl = config["Services:OrderApi"] ?? "http://order-api:8080";
            var createOrder = new CreateOrderDto(
                dto.CustomerEmail,
                cart.Items.Select(i => new OrderItemDto(Guid.Parse(i.ProductId), i.ProductName, i.UnitPrice, i.Quantity)).ToList()
            );

            var response = await httpClient.PostAsJsonAsync($"{orderApiUrl}/api/orders", createOrder);
            if (!response.IsSuccessStatusCode)
                return Results.Problem("Failed to create order");

            var order = await response.Content.ReadFromJsonAsync<OrderDto>();
            await cartService.ClearCartAsync(buyerId);
            return Results.Ok(order);
        });
    }

    private static CartDto ToDto(Cart cart) => new(
        cart.BuyerId,
        cart.Items.Select(i => new CartItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity)).ToList(),
        cart.TotalPrice);
}
