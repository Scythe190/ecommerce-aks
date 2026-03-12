namespace EShop.Contracts.DTOs;

public record ProductDto(
    string Id,
    string Name,
    string Description,
    decimal Price,
    string ImageUrl,
    string CategoryId,
    string CategoryName,
    int StockQuantity);

public record ProductListDto(
    List<ProductDto> Products,
    int TotalCount);

public record CreateProductDto(
    string Name,
    string Description,
    decimal Price,
    string ImageUrl,
    string CategoryId);
