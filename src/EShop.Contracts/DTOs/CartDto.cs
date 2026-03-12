namespace EShop.Contracts.DTOs;

public record CartDto(
    string BuyerId,
    List<CartItemDto> Items,
    decimal TotalPrice);

public record CartItemDto(
    string ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity);

public record AddCartItemDto(
    string ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity);

public record UpdateCartItemDto(int Quantity);

public record CheckoutDto(string CustomerEmail);
