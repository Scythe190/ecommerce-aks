using Azure.Messaging.ServiceBus;
using System.Text.Json;
using EShop.Contracts.Events;
using EShop.PaymentApi.Services;

namespace EShop.PaymentApi.Workers;

public class OrderPlacedHandler : BackgroundService
{
    private readonly ServiceBusClient _client;
    private readonly PaymentProcessor _processor;
    private readonly ILogger<OrderPlacedHandler> _logger;

    public OrderPlacedHandler(ServiceBusClient client, PaymentProcessor processor, ILogger<OrderPlacedHandler> logger)
    {
        _client = client;
        _processor = processor;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var processorOptions = new ServiceBusProcessorOptions
        {
            MaxConcurrentCalls = 5,
            AutoCompleteMessages = false
        };

        var processor = _client.CreateProcessor("order-placed", "payment-processor", processorOptions);

        processor.ProcessMessageAsync += async args =>
        {
            try
            {
                var orderPlaced = JsonSerializer.Deserialize<OrderPlaced>(args.Message.Body.ToString());
                if (orderPlaced is not null)
                {
                    await _processor.ProcessPaymentAsync(orderPlaced);
                    await args.CompleteMessageAsync(args.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing OrderPlaced message");
                await args.AbandonMessageAsync(args.Message);
            }
        };

        processor.ProcessErrorAsync += args =>
        {
            _logger.LogError(args.Exception, "Service Bus processor error: {Source}", args.ErrorSource);
            return Task.CompletedTask;
        };

        await processor.StartProcessingAsync(stoppingToken);
        _logger.LogInformation("OrderPlacedHandler started listening on order-placed/payment-processor");

        await Task.Delay(Timeout.Infinite, stoppingToken);
        await processor.StopProcessingAsync();
    }
}
