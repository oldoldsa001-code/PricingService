using PricingService.Application.Dtos;

namespace PricingService.Application.Service.Price;

public interface IPricingService
{
    List<ProductPriceDto> GetProductsPrices(int inventoryId, DateTime? at = null, bool? isSpecial = null);
}
