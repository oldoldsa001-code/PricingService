using PricingService.Domain.Entities;

namespace PricingService.Application.IService;

public interface IInventoryRepository
{
    Inventory? GetById(int id);
    IEnumerable<Inventory> GetAll();

    void Upsert(Inventory inventory);
}
