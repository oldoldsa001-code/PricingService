namespace PricingService.Domain.ValueObjects
{
    public readonly struct TimeRange
    {
        public TimeOnly Start { get; }
        public TimeOnly End { get; }



        public TimeRange(TimeOnly start, TimeOnly end)
        {
            Start = start;
            End = end;
        }



        public bool Contains(TimeOnly t)
        {
            if (Start <= End)
            {
                return t >= Start && t < End;
            }
            else
            {
                return t >= Start || t < End;
            }
        }



        public static TimeRange Daily(TimeOnly start, TimeOnly end)
        {
            return new TimeRange(start, end);
        }
    }
}
