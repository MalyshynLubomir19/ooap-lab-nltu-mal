using System;

namespace Lab4_Bridge
{
    // Інтерфейс РЕАЛІЗАЦІЇ (Implementor) - основні функції калькулятора:
    // запит ціни одиниці товару та ціна доставки.
    interface ICalculatorImpl
    {
        string Name { get; }

        decimal GetUnitPrice(string id, int quantity);

        decimal GetDeliveryPrice(decimal goodsSum, int totalQuantity);

        string DeliveryDescription { get; }
    }
}
