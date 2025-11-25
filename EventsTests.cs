using Lab9.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab9Tests
{
    [TestClass]
    public class EventsTests
    {
        [TestMethod]
        public void MarketClosedEvent_IsTriggeredCorrectly()
        {
            var exchange = new StockExchange(100m);
            bool eventFired = false;

            exchange.MarketClosed += (s, e) => eventFired = true;
            exchange.CloseMarket();

            Assert.IsTrue(eventFired);
        }

        [TestMethod]
        public void PriceChangedEvent_IsTriggeredCorrectly()
        {
            var exchange = new StockExchange(100m);
            decimal observedPrice = 0m;

            exchange.PriceChanged += price => observedPrice = price;
            exchange.UpdatePrice(123.45m);

            Assert.AreEqual(123.45m, observedPrice);
        }
    }
}
