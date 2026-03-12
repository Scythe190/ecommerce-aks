using System.Net.Http.Json;
using EShop.Contracts.DTOs;

namespace EShop.WebSpa.Services;

public class CartApiClient
{
    private readonly HttpClient _http;

    public CartApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<CartDto?> GetCartAsync(string buyerId)
    {
        return await _http.GetFromJsonAsync<CartDto>($"/api/cart/{buyerId}");
    }

    public async Task<CartDto?> AddItemAsync(string buyerId, AddCartItemDto item)
    {
        var response = await _http.PostAsJsonAsync($"/api/cart/{buyerId}/items", item);
        return await response.Content.ReadFromJsonAsync<CartDto>();
    }

    public async Task<CartDto?> UpdateItemAsync(string buyerId, string productId, int quantity)
    {
        var response = await _http.PutAsJsonAsync($"/api/cart/{buyerId}/items/{productId}", new UpdateCartItemDto(quantity));
        return await response.Content.ReadFromJsonAsync<CartDto>();
    }

    public async Task RemoveItemAsync(string buyerId, string productId)
    {
        await _http.DeleteAsync($"/api/cart/{buyerId}/items/{productId}");
    }

    public async Task<OrderDto?> CheckoutAsync(string buyerId, string email)
    {
        var response = await _http.PostAsJsonAsync($"/api/cart/{buyerId}/checkout", new CheckoutDto(email));
        return await response.Content.ReadFromJsonAsync<OrderDto>();
    }
}
