using Azure.Messaging.ServiceBus;
using System.Text.Json;
using EShop.Contracts.Events;

namespace EShop.NotificationWorker.Workers;

public class NotificationHandler : BackgroundService
{
    private readonly ServiceBusClient _client;
    private readonly ILogger<NotificationHandler> _logger;

    public NotificationHandler(ServiceBusClient client, ILogger<NotificationHandler> logger)
    {
        _client = client;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var processorOptions = new ServiceBusProcessorOptions
        {
            MaxConcurrentCalls = 5,
            AutoCompleteMessages = false
        };

        var processor = _client.CreateProcessor("payment-completed", "notification-handler", processorOptions);

        processor.ProcessMessageAsync += async args =>
        {
            try
            {
                var paymentCompleted = JsonSerializer.Deserialize<PaymentCompleted>(args.Message.Body.ToString());
                if (paymentCompleted is not null)
                {
                    // Simulate sending email notification
                    _logger.LogInformation(
                        "========================================");
                    _logger.LogInformation(
                        "ORDER CONFIRMATION NOTIFICATION");
                    _logger.LogInformation(
                        "Order ID: {OrderId}", paymentCompleted.OrderId);
                    _logger.LogInformation(
                        "Payment ID: {PaymentId}", paymentCompleted.PaymentId);
                    _logger.LogInformation(
                        "Amount: {Amount:C}", paymentCompleted.Amount);
                    _logger.LogInformation(
                        "Completed At: {CompletedAt}", paymentCompleted.CompletedAt);
                    _logger.LogInformation(
                        "Status: Payment Successful - Order Confirmed!");
                    _logger.LogInformation(
                        "========================================");

                    await args.CompleteMessageAsync(args.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing notification for PaymentCompleted message");
                await args.AbandonMessageAsync(args.Message);
            }
        };

        processor.ProcessErrorAsync += args =>
        {
            _logger.LogError(args.Exception, "Service Bus processor error: {Source}", args.ErrorSource);
            return Task.CompletedTask;
        };

        await processor.StartProcessingAsync(stoppingToken);
        _logger.LogInformation("NotificationHandler started listening on payment-completed/notification-handler");

        await Task.Delay(Timeout.Infinite, stoppingToken);
        await processor.StopProcessingAsync();
    }
}
