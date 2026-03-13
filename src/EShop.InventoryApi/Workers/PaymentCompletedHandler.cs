using EShop.Contracts.Events;
using EShop.Contracts.Messaging;

namespace EShop.InventoryApi.Workers;

public class PaymentCompletedHandler : BackgroundService
{
    private readonly IMessageBus _messageBus;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PaymentCompletedHandler> _logger;

    public PaymentCompletedHandler(IMessageBus messageBus, IServiceScopeFactory scopeFactory, ILogger<PaymentCompletedHandler> logger)
    {
        _messageBus = messageBus;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("PaymentCompletedHandler started listening on payment-completed/inventory-handler");

        await _messageBus.SubscribeAsync<PaymentCompleted>("payment-completed", "inventory-handler", async paymentCompleted =>
        {
            try
            {
                _logger.LogInformation("Processing inventory update for order {OrderId}", paymentCompleted.OrderId);
                // In a real system, we'd look up order items and decrement stock
                // For now, just log it
                _logger.LogInformation("Inventory updated for order {OrderId}", paymentCompleted.OrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing PaymentCompleted message");
            }
        }, stoppingToken);
    }
}
