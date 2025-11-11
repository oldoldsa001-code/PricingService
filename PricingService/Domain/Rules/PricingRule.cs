using PricingService.Domain.ValueObjects;
using System;

namespace PricingService.Domain.Rules
{
    public sealed class PricingRule
    {
        public Guid ProductId { get; }
        public long MarketingPrice { get; }
        public TimeRange? Range { get; }
        public bool IsSpecial { get; }

        public PricingRule(Guid productId, long marketingPrice, TimeRange? range, bool isSpecial)
        {
            ProductId = productId;
            MarketingPrice = marketingPrice;
            Range = range;
            IsSpecial = isSpecial;
        }

        public bool IsActiveAt(TimeOnly now)
        {
            if (IsSpecial)
            {
                return true;
            }

            if (!Range.HasValue)
            {
                return false;
            }

            return Range.Value.Contains(now);
        }

    }
}
