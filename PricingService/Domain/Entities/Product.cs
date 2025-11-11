namespace PricingService.Domain.Entities;

public sealed class Product
{
    public Guid Id { get; }
    public string Name { get; }
    public long BasePrice { get; } 

    public Product(Guid id, string name, long basePrice)
    {
        Id = id;
        Name = name;
        BasePrice = basePrice;
    }

}
