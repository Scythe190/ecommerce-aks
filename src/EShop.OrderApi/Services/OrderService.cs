using Microsoft.EntityFrameworkCore;
using EShop.OrderApi.Data;
using EShop.OrderApi.Models;
using EShop.Contracts.Events;
using EShop.Contracts.Messaging;

namespace EShop.OrderApi.Services;

public class OrderService
{
    private readonly OrderDbContext _db;
    private readonly IMessageBus _messageBus;
    private readonly ILogger<OrderService> _logger;

    public OrderService(OrderDbContext db, IMessageBus messageBus, ILogger<OrderService> logger)
    {
        _db = db;
        _messageBus = messageBus;
        _logger = logger;
    }

    public async Task<Order> CreateOrderAsync(string customerEmail, List<OrderItem> items)
    {
        var order = new Order
        {
            CustomerEmail = customerEmail,
            TotalAmount = items.Sum(i => i.UnitPrice * i.Quantity),
            Items = items
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Order {OrderId} created for {Email}, total: {Total}", order.Id, customerEmail, order.TotalAmount);

        var orderEvent = new OrderPlaced(
            order.Id,
            order.CustomerEmail,
            order.TotalAmount,
            order.Items.Select(i => new OrderPlacedItem(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity)).ToList(),
            order.CreatedAt);

        await _messageBus.PublishAsync("order-placed", orderEvent);
        _logger.LogInformation("OrderPlaced event published for order {OrderId}", order.Id);

        return order;
    }

    public async Task<Order?> GetOrderAsync(Guid id)
    {
        return await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<List<Order>> GetOrdersByEmailAsync(string email)
    {
        return await _db.Orders.Include(o => o.Items)
            .Where(o => o.CustomerEmail == email)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<Order?> UpdateStatusAsync(Guid id, OrderStatus status)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null) return null;
        order.Status = status;
        await _db.SaveChangesAsync();
        _logger.LogInformation("Order {OrderId} status updated to {Status}", id, status);
        return order;
    }
}
