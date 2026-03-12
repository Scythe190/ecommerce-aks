using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using EShop.CartApi.Models;

namespace EShop.CartApi.Services;

public class CartService
{
    private readonly IDistributedCache _cache;
    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
    };

    public CartService(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<Cart> GetCartAsync(string buyerId)
    {
        var data = await _cache.GetStringAsync($"cart:{buyerId}");
        if (data is null)
            return new Cart { BuyerId = buyerId };
        return JsonSerializer.Deserialize<Cart>(data) ?? new Cart { BuyerId = buyerId };
    }

    public async Task<Cart> AddItemAsync(string buyerId, CartItem item)
    {
        var cart = await GetCartAsync(buyerId);
        var existing = cart.Items.FirstOrDefault(i => i.ProductId == item.ProductId);
        if (existing is not null)
        {
            existing.Quantity += item.Quantity;
        }
        else
        {
            cart.Items.Add(item);
        }
        await SaveCartAsync(cart);
        return cart;
    }

    public async Task<Cart> UpdateItemAsync(string buyerId, string productId, int quantity)
    {
        var cart = await GetCartAsync(buyerId);
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item is not null)
        {
            if (quantity <= 0)
                cart.Items.Remove(item);
            else
                item.Quantity = quantity;
        }
        await SaveCartAsync(cart);
        return cart;
    }

    public async Task<Cart> RemoveItemAsync(string buyerId, string productId)
    {
        var cart = await GetCartAsync(buyerId);
        cart.Items.RemoveAll(i => i.ProductId == productId);
        await SaveCartAsync(cart);
        return cart;
    }

    public async Task ClearCartAsync(string buyerId)
    {
        await _cache.RemoveAsync($"cart:{buyerId}");
    }

    private async Task SaveCartAsync(Cart cart)
    {
        var data = JsonSerializer.Serialize(cart);
        await _cache.SetStringAsync($"cart:{cart.BuyerId}", data, CacheOptions);
    }
}
