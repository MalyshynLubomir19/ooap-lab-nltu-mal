using System;

namespace Lab4_Bridge
{
    // Конкретна реалізація А - роздрібний калькулятор.
    // Ціна = базова ціна з прайсу.
    // Доставка поштою: 90 грн + 5 грн за кожну одиницю, безкоштовно від 2000 грн.
    class RetailCalculator : ICalculatorImpl
    {
        private const decimal FreeDeliveryFrom = 2000m;

        public string Name
        {
            get { return "роздрібний"; }
        }

        public string DeliveryDescription
        {
            get { return "пошта: 90 грн + 5 грн/од., безкоштовно від " + FreeDeliveryFrom.ToString("0") + " грн"; }
        }

        public decimal GetUnitPrice(string id, int quantity)
        {
            return PriceList.GetBasePrice(id);
        }

        public decimal GetDeliveryPrice(decimal goodsSum, int totalQuantity)
        {
            if (goodsSum >= FreeDeliveryFrom)
                return 0;
            return 90m + 5m * totalQuantity;
        }
    }

    // Конкретна реалізація Б - оптовий калькулятор.
    // Ціна: -15% від базової, а від 50 штук одного товару -20%.
    // Доставка вантажним перевізником: 450 грн, безкоштовно від 15000 грн.
    class WholesaleCalculator : ICalculatorImpl
    {
        private const decimal FreeDeliveryFrom = 15000m;

        public string Name
        {
            get { return "оптовий"; }
        }

        public string DeliveryDescription
        {
            get { return "перевізник: 450 грн, безкоштовно від " + FreeDeliveryFrom.ToString("0") + " грн"; }
        }

        public decimal GetUnitPrice(string id, int quantity)
        {
            decimal discount = quantity >= 50 ? 0.20m : 0.15m;
            return Math.Round(PriceList.GetBasePrice(id) * (1 - discount), 2);
        }

        public decimal GetDeliveryPrice(decimal goodsSum, int totalQuantity)
        {
            if (goodsSum >= FreeDeliveryFrom)
                return 0;
            return 450m;
        }
    }
}
