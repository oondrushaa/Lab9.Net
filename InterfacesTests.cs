using Lab9.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab9Tests
{
    [TestClass]
    public class InterfacesTests
    {
        [TestMethod]
        public void Classes_ImplementRequiredInterfaces()
        {
            var oil = new OilCompany("TestOil", new TestLogger());
            var ins = new InsuranceCompany("TestIns", new TestLogger());
            var bot = new TradingBot("TestBot", new TestLogger());

            // OilCompany
            Assert.IsInstanceOfType(oil, typeof(ISubscriber));
            Assert.IsInstanceOfType(oil, typeof(IReportable));

            // InsuranceCompany
            Assert.IsInstanceOfType(ins, typeof(ISubscriber));
            Assert.IsInstanceOfType(ins, typeof(IReportable));

            // TradingBot
            Assert.IsInstanceOfType(bot, typeof(ISubscriber));
            Assert.IsInstanceOfType(bot, typeof(IReportable));
            Assert.IsInstanceOfType(bot, typeof(IAnalytics));
        }

        private class TestLogger : ILogger
        {
            public void Log(string message) { }
        }
    }
}
