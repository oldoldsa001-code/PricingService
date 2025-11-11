namespace PricingService.Domain.Entities;

public sealed class InventoryItem
{
    public Guid ProductId { get; }
    public InventoryItem(Guid productId)
    {
        ProductId = productId;
    }

}
