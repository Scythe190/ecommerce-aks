namespace EShop.InventoryApi.Models;

public class InventoryItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ProductId { get; set; } = string.Empty;
    public int QuantityAvailable { get; set; }
    public int QuantityReserved { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}
