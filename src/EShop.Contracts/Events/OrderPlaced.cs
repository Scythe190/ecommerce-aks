namespace EShop.Contracts.Events;

public record OrderPlaced(
    Guid OrderId,
    string CustomerEmail,
    decimal TotalAmount,
    List<OrderPlacedItem> Items,
    DateTime PlacedAt);

public record OrderPlacedItem(
    string ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity);
