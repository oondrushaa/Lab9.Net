using System;

namespace Lab9.Net
{
    // Загальний інтерфейс підписника на зміну ціни
    public interface ISubscriber
    {
        void OnPriceChanged(decimal newPrice);
    }
}