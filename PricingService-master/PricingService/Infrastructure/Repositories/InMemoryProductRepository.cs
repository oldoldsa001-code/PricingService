using PricingService.Application.IService;
using PricingService.Application.Service;
using PricingService.Domain.Entities;
using System;
using System.Collections.Generic;

namespace PricingService.Infrastructure.Repositories
{
    public sealed class InMemoryProductRepository : IProductRepository
    {
        private readonly Dictionary<Guid, Product> _store;

        public InMemoryProductRepository(IEnumerable<Product> seed)
        {
            _store = new Dictionary<Guid, Product>();

            foreach (var product in seed)
            {
                _store.Add(product.Id, product);
            }
        }


        public Product? GetById(Guid id)
        {
            Product product;
            if (_store.TryGetValue(id, out product))
            {
                return product;
            }
            else
            {
                return null;
            }
        }


        public IEnumerable<Product> GetByIds(IEnumerable<Guid> ids)
        {
            var result = new List<Product>();

            foreach (var id in ids)
            {
                var product = GetById(id);
                if (product != null)
                {
                    result.Add(product);
                }
            }

            return result;
        }


        public IEnumerable<Product> GetAll()
        {
            return _store.Values;
        }
    }
}
