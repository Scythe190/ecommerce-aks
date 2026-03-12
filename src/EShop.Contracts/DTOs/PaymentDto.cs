namespace EShop.Contracts.DTOs;

public record PaymentDto(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    string Status,
    DateTime? ProcessedAt);
