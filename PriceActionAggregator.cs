namespace Lab9.Net
{
    public delegate void PriceChangedHandler(decimal newPrice);

    public static class PriceActionAggregator
    {
        public static PriceChangedHandler BuildAggregator(params ISubscriber[] subscribers)
        {
            PriceChangedHandler? agg = null;
            foreach (var sub in subscribers)
            {
                agg += sub.OnPriceChanged;
            }
            return agg!;
        }
    }
}
