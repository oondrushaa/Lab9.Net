using System;

namespace Lab9.Net
{
    public class OilCompany : ISubscriber, IReportable
    {
        private readonly ILogger _logger;
        public string Name { get; }
        public decimal Revenue { get; private set; }

        public OilCompany(string name, ILogger logger)
        {
            Name = name;
            _logger = logger;
        }

        public void OnPriceChanged(decimal newPrice)
        {
            Revenue = Math.Round(newPrice * 15m, 2);
            _logger.Log($"OilCompany {Name}: прибуток = {Revenue}");
        }

        public string GetReport() => $"OilCompany {Name}: фінальний прибуток = {Revenue}";
    }
}
