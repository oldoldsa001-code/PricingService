using PricingService.Domain.Entities;

namespace PricingService.Application.IService;

public interface IProductRepository
{
    Product? GetById(Guid id);
    IEnumerable<Product> GetByIds(IEnumerable<Guid> ids);
    IEnumerable<Product> GetAll();
}
