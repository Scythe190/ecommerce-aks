namespace EShop.Contracts.DTOs;

public record OrderDto(
    Guid Id,
    string CustomerEmail,
    string Status,
    decimal TotalAmount,
    List<OrderItemDto> Items,
    DateTime CreatedAt);

public record OrderItemDto(
    string ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity);

public record CreateOrderDto(
    string CustomerEmail,
    List<OrderItemDto> Items);
