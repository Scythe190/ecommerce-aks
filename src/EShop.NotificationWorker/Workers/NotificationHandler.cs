using EShop.Contracts.Events;
using EShop.Contracts.Messaging;

namespace EShop.NotificationWorker.Workers;

public class NotificationHandler : BackgroundService
{
    private readonly IMessageBus _messageBus;
    private readonly ILogger<NotificationHandler> _logger;

    public NotificationHandler(IMessageBus messageBus, ILogger<NotificationHandler> logger)
    {
        _messageBus = messageBus;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("NotificationHandler started listening on payment-completed/notification-handler");

        await _messageBus.SubscribeAsync<PaymentCompleted>("payment-completed", "notification-handler", async paymentCompleted =>
        {
            try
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing notification for PaymentCompleted message");
            }
        }, stoppingToken);
    }
}
