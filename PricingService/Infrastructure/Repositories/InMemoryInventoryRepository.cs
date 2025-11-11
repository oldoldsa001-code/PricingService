using PricingService.Application.IService;
using PricingService.Domain.Entities;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace PricingService.Infrastructure.Repositories
{
    public sealed class InMemoryInventoryRepository : IInventoryRepository
    {
        private readonly Dictionary<int, Inventory> _store;
        private readonly ConcurrentDictionary<int, Inventory> _inventories = new();
        public InMemoryInventoryRepository(IEnumerable<Inventory> seed)
        {
            _store = new Dictionary<int, Inventory>();

            foreach (var item in seed)
            {
                _store.Add(item.Id, item);
            }
        }



        public Inventory? GetById(int id)
        {
            Inventory inv;
            if (_store.TryGetValue(id, out inv))
            {
                return inv;
            }
            else
            {
                return null;
            }
        }



        public IEnumerable<Inventory> GetAll()
        {
            return _store.Values;
        }

        public void Upsert(Inventory inventory)
        {
            _inventories[inventory.Id] = inventory;
        }
    }
}
