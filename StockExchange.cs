using System;
using System.Collections.Generic;

namespace Lab9.Net
{
    public class StockExchange
    {
        public event PriceChangedHandler? PriceChanged;
        public event EventHandler? MarketClosed;

        public decimal CurrentPrice { get; private set; }
        private readonly Random _rnd = new();

        private readonly List<IReportable> _reportables = new();

        public StockExchange(decimal initialPrice = 100m)
        {
            CurrentPrice = initialPrice;
        }

        public void RegisterSubscriber(ISubscriber subscriber)
        {
            PriceChanged += subscriber.OnPriceChanged;

            if (subscriber is IReportable reportable)
                _reportables.Add(reportable);
        }

        public void UpdatePrice(decimal newPrice)
        {
            CurrentPrice = newPrice;
            PriceChanged?.Invoke(newPrice);
        }

        public void RandomPriceTick()
        {
            var changePercent = (decimal)(_rnd.NextDouble() * 5.0 - 2.0);
            var multiplier = 1 + changePercent / 100m;
            var newPrice = Math.Round(CurrentPrice * multiplier, 2);
            UpdatePrice(newPrice);
        }

        public void CloseMarket()
        {
            Console.WriteLine("=== ФІНАЛЬНІ ЗВІТИ ===");
            foreach (var r in _reportables)
            {
                Console.WriteLine(r.GetReport());

                if (r is IAnalytics a)
                    Console.WriteLine(a.GenerateReport());
            }

            MarketClosed?.Invoke(this, EventArgs.Empty);
        }
    }
}
