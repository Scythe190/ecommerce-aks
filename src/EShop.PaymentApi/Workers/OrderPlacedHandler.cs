using EShop.Contracts.Events;
using EShop.Contracts.Messaging;
using EShop.PaymentApi.Services;

namespace EShop.PaymentApi.Workers;

public class OrderPlacedHandler : BackgroundService
{
    private readonly IMessageBus _messageBus;
    private readonly PaymentProcessor _processor;
    private readonly ILogger<OrderPlacedHandler> _logger;

    public OrderPlacedHandler(IMessageBus messageBus, PaymentProcessor processor, ILogger<OrderPlacedHandler> logger)
    {
        _messageBus = messageBus;
        _processor = processor;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OrderPlacedHandler started listening on order-placed/payment-processor");

        await _messageBus.SubscribeAsync<OrderPlaced>("order-placed", "payment-processor", async orderPlaced =>
        {
            try
            {
                await _processor.ProcessPaymentAsync(orderPlaced);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing OrderPlaced message");
            }
        }, stoppingToken);
    }
}
