namespace PricingService.Application.Dtos;

public sealed class ProductPriceDto
{
    public required string Name { get; init; }
    public long Price { get; init; }
}
