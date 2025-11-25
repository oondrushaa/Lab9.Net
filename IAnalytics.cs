using System;

namespace Lab9.Net
{
    // Інтерфейс для отримання аналітики/звітів (TradingBot реалізує його)
    public interface IAnalytics
    {
        string GenerateReport();
    }
}