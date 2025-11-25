using System;

namespace Lab9.Net
{
    public class TradingBot : ISubscriber, IReportable, IAnalytics
    {
        private readonly ILogger _logger;
        public string BotName { get; }
        public int TradesExecuted { get; private set; }
        public decimal LastSeenPrice { get; private set; }

        public TradingBot(string name, ILogger logger)
        {
            BotName = name;
            _logger = logger;
        }

        public void OnPriceChanged(decimal newPrice)
        {
            LastSeenPrice = newPrice;

            if (newPrice < 95)
                ExecuteTrade("BUY", newPrice);
            else if (newPrice > 105)
                ExecuteTrade("SELL", newPrice);
            else
                _logger.Log($"Bot {BotName}: HOLD при ціні {newPrice}");
        }

        private void ExecuteTrade(string action, decimal price)
        {
            TradesExecuted++;
            _logger.Log($"Bot {BotName}: {action} @ {price}");
        }

        public string GetReport() => $"TradingBot {BotName}: фінальний стан угод = {TradesExecuted}";

        public string GenerateReport() => $"TradingBot {BotName}: угод виконано = {TradesExecuted}, остання ціна = {LastSeenPrice}";
    }
}
