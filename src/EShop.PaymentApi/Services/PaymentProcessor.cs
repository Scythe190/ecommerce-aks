using Azure.Messaging.ServiceBus;
using System.Text.Json;
using EShop.PaymentApi.Data;
using EShop.PaymentApi.Models;
using EShop.Contracts.Events;

namespace EShop.PaymentApi.Services;

public class PaymentProcessor
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ServiceBusClient _serviceBusClient;
    private readonly ILogger<PaymentProcessor> _logger;

    public PaymentProcessor(IServiceScopeFactory scopeFactory, ServiceBusClient serviceBusClient, ILogger<PaymentProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _serviceBusClient = serviceBusClient;
        _logger = logger;
    }

    public async Task ProcessPaymentAsync(OrderPlaced orderEvent)
    {
        _logger.LogInformation("Processing payment for order {OrderId}, amount: {Amount}", orderEvent.OrderId, orderEvent.TotalAmount);

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();

        var payment = new Payment
        {
            OrderId = orderEvent.OrderId,
            Amount = orderEvent.TotalAmount,
            Status = PaymentStatus.Pending
        };

        db.Payments.Add(payment);
        await db.SaveChangesAsync();

        // Simulate payment processing (1-3 second delay, 95% success rate)
        await Task.Delay(Random.Shared.Next(1000, 3000));
        var success = Random.Shared.NextDouble() < 0.95;

        payment.Status = success ? PaymentStatus.Completed : PaymentStatus.Failed;
        payment.ProcessedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        if (success)
        {
            _logger.LogInformation("Payment {PaymentId} completed for order {OrderId}", payment.Id, orderEvent.OrderId);

            var completedEvent = new PaymentCompleted(orderEvent.OrderId, payment.Id, payment.Amount, payment.ProcessedAt.Value);
            var sender = _serviceBusClient.CreateSender("payment-completed");
            var message = new ServiceBusMessage(JsonSerializer.Serialize(completedEvent))
            {
                ContentType = "application/json",
                Subject = nameof(PaymentCompleted)
            };
            await sender.SendMessageAsync(message);
            await sender.DisposeAsync();

            _logger.LogInformation("PaymentCompleted event published for order {OrderId}", orderEvent.OrderId);
        }
        else
        {
            _logger.LogWarning("Payment {PaymentId} failed for order {OrderId}", payment.Id, orderEvent.OrderId);
        }
    }
}
