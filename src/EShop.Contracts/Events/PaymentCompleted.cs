namespace EShop.Contracts.Events;

public record PaymentCompleted(
    Guid OrderId,
    Guid PaymentId,
    decimal Amount,
    DateTime CompletedAt);
