namespace EShop.Contracts.DTOs;

public record InventoryDto(
    string ProductId,
    int QuantityAvailable,
    int QuantityReserved,
    DateTime LastUpdated);

public record SetStockDto(int Quantity);

public record ReserveStockDto(
    Guid OrderId,
    List<ReserveStockItemDto> Items);

public record ReserveStockItemDto(
    string ProductId,
    int Quantity);
