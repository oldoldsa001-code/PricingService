using System;
using System.Collections.Generic;
using System.Linq;
using PricingService.Application.Dtos;
using PricingService.Application.IService;

namespace PricingService.Application.Service.Price
{
    public sealed class PricingService : IPricingService
    {
        private readonly IInventoryRepository _inventoryRepo;
        private readonly IProductRepository _productRepo;

        public PricingService(IInventoryRepository inventoryRepo, IProductRepository productRepo)
        {
            _inventoryRepo = inventoryRepo;
            _productRepo = productRepo;
        }

        public List<ProductPriceDto> GetProductsPrices(int inventoryId, DateTime? at = null, bool? isSpecial = null)
        {
            var inv = _inventoryRepo.GetById(inventoryId);
            if (inv == null)
            {
                throw new KeyNotFoundException($"انباری با شناسه {inventoryId} پیدا نشد.");
            }

            var now = (at ?? DateTime.UtcNow).ToLocalTime();
            var nowTime = TimeOnly.FromDateTime(now);

            bool specialMode;
            if (isSpecial.HasValue)
            {
                specialMode = isSpecial.Value;
            }
            else
            {
                specialMode = inv.IsSpecialActive;
            }

            var productIds = new List<Guid>();
            foreach (var item in inv.Items)
            {
                productIds.Add(item.ProductId);
            }

            var productsList = _productRepo.GetByIds(productIds);
            var products = new Dictionary<Guid, Domain.Entities.Product>();

            foreach (var p in productsList)
            {
                products[p.Id] = p;
            }

            var result = new List<ProductPriceDto>(productIds.Count);

            foreach (var pid in productIds)
            {
                if (!products.ContainsKey(pid))
                {
                    continue;
                }

                var product = products[pid];

                var rulesForProduct = new List<Domain.Rules.PricingRule>();


                foreach (var rule in inv.Rules)
                {
                    if (rule.ProductId == pid)
                    {
                        rulesForProduct.Add(rule);
                    }
                }

                long marketing = 0;





                if (specialMode)
                {
                    Domain.Rules.PricingRule specialRule = null;
                    foreach (var rule in rulesForProduct)
                    {
                        if (rule.IsSpecial)
                        {
                            specialRule = rule;
                            break;
                        }
                    }

                    if (specialRule != null)
                    {
                        marketing = specialRule.MarketingPrice;
                    }
                }
                else
                {
                    var activeRules = new List<Domain.Rules.PricingRule>();



                    foreach (var rule in rulesForProduct)
                    {
                        if (!rule.IsSpecial && rule.IsActiveAt(nowTime))
                        {
                            activeRules.Add(rule);
                        }
                    }

                    activeRules.Sort((r1, r2) => r2.MarketingPrice.CompareTo(r1.MarketingPrice));



                    Domain.Rules.PricingRule active = null;
                    if (activeRules.Count > 0)
                    {
                        active = activeRules[0];
                    }

                    if (active != null)
                    {
                        marketing = active.MarketingPrice;
                    }
                }

                long finalPrice = product.BasePrice + marketing;

                var dto = new ProductPriceDto
                {
                    Name = product.Name,
                    Price = finalPrice
                };

                result.Add(dto);

            }

            return result;
        }
    }
}
