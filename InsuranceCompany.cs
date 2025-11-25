using System;

namespace Lab9.Net
{
    public class InsuranceCompany : ISubscriber, IReportable
    {
        private readonly ILogger _logger;
        public string Name { get; }
        public decimal Risk { get; private set; }

        public InsuranceCompany(string name, ILogger logger)
        {
            Name = name;
            _logger = logger;
        }

        public void OnPriceChanged(decimal newPrice)
        {
            Risk = Math.Round(newPrice / 4m, 2);
            _logger.Log($"InsuranceCompany {Name}: ризик = {Risk}");
        }

        public string GetReport() => $"InsuranceCompany {Name}: фінальний ризик = {Risk}";
    }
}
