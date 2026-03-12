using System.Net.Http.Json;
using EShop.Contracts.DTOs;

namespace EShop.WebSpa.Services;

public class OrderApiClient
{
    private readonly HttpClient _http;

    public OrderApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<OrderDto>?> GetOrdersAsync(string email)
    {
        return await _http.GetFromJsonAsync<List<OrderDto>>($"/api/orders?email={Uri.EscapeDataString(email)}");
    }

    public async Task<OrderDto?> GetOrderAsync(Guid id)
    {
        return await _http.GetFromJsonAsync<OrderDto>($"/api/orders/{id}");
    }

    public async Task<PaymentDto?> GetPaymentAsync(Guid orderId)
    {
        try
        {
            return await _http.GetFromJsonAsync<PaymentDto>($"/api/payments/{orderId}");
        }
        catch
        {
            return null;
        }
    }
}
