using Lab9.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab9Tests
{
    [TestClass]
    public class ClassesAndSubscribersTests
    {
        private class TestLogger : ILogger
        {
            public string LastMessage { get; private set; } = "";
            public void Log(string message) => LastMessage = message;
        }

        [TestMethod]
        public void OilCompany_OnPriceChanged_CalculatesRevenueCorrectly()
        {
            var logger = new TestLogger();
            var oil = new OilCompany("TestOil", logger);

            oil.OnPriceChanged(10m);

            Assert.AreEqual(150m, oil.Revenue);
            StringAssert.Contains(logger.LastMessage, "TestOil: прибуток = 150");
        }

        [TestMethod]
        public void InsuranceCompany_OnPriceChanged_CalculatesRiskCorrectly()
        {
            var logger = new TestLogger();
            var ins = new InsuranceCompany("TestIns", logger);

            ins.OnPriceChanged(20m);

            Assert.AreEqual(5m, ins.Risk);
            StringAssert.Contains(logger.LastMessage, "TestIns: ризик = 5");
        }

        [TestMethod]
        public void TradingBot_OnPriceChanged_BuySellHoldLogicWorks()
        {
            var logger = new TestLogger();
            var bot = new TradingBot("TestBot", logger);

            bot.OnPriceChanged(90m); // BUY
            Assert.AreEqual(1, bot.TradesExecuted);
            StringAssert.Contains(logger.LastMessage, "BUY");

            bot.OnPriceChanged(110m); // SELL
            Assert.AreEqual(2, bot.TradesExecuted);
            StringAssert.Contains(logger.LastMessage, "SELL");

            bot.OnPriceChanged(100m); // HOLD
            Assert.AreEqual(2, bot.TradesExecuted);
            StringAssert.Contains(logger.LastMessage, "HOLD");
        }

        [TestMethod]
        public void PriceChangedEvent_InvokesSubscribersCorrectly()
        {
            var oil = new OilCompany("TestOil", new TestLogger());
            var ins = new InsuranceCompany("TestIns", new TestLogger());
            var bot = new TradingBot("TestBot", new TestLogger());

            var aggregator = PriceActionAggregator.BuildAggregator(oil, ins, bot);
            aggregator(100m); // 100 → HOLD для бота

            Assert.AreEqual(1500m, oil.Revenue);    // 100 * 15
            Assert.AreEqual(25m, ins.Risk);        // 100 / 4
            Assert.AreEqual(0, bot.TradesExecuted); // HOLD → угод не додано
        }
    }
}
