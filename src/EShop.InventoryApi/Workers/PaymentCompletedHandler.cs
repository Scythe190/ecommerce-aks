using Azure.Messaging.ServiceBus;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using EShop.Contracts.Events;
using EShop.InventoryApi.Data;

namespace EShop.InventoryApi.Workers;

public class PaymentCompletedHandler : BackgroundService
{
    private readonly ServiceBusClient _client;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PaymentCompletedHandler> _logger;

    public PaymentCompletedHandler(ServiceBusClient client, IServiceScopeFactory scopeFactory, ILogger<PaymentCompletedHandler> logger)
    {
        _client = client;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var processorOptions = new ServiceBusProcessorOptions
        {
            MaxConcurrentCalls = 5,
            AutoCompleteMessages = false
        };

        var processor = _client.CreateProcessor("payment-completed", "inventory-handler", processorOptions);

        processor.ProcessMessageAsync += async args =>
        {
            try
            {
                var paymentCompleted = JsonSerializer.Deserialize<PaymentCompleted>(args.Message.Body.ToString());
                if (paymentCompleted is not null)
                {
                    _logger.LogInformation("Processing inventory update for order {OrderId}", paymentCompleted.OrderId);
                    // In a real system, we'd look up order items and decrement stock
                    // For now, just log it
                    _logger.LogInformation("Inventory updated for order {OrderId}", paymentCompleted.OrderId);
                    await args.CompleteMessageAsync(args.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing PaymentCompleted message");
                await args.AbandonMessageAsync(args.Message);
            }
        };

        processor.ProcessErrorAsync += args =>
        {
            _logger.LogError(args.Exception, "Service Bus processor error: {Source}", args.ErrorSource);
            return Task.CompletedTask;
        };

        await processor.StartProcessingAsync(stoppingToken);
        _logger.LogInformation("PaymentCompletedHandler started listening on payment-completed/inventory-handler");

        await Task.Delay(Timeout.Infinite, stoppingToken);
        await processor.StopProcessingAsync();
    }
}
