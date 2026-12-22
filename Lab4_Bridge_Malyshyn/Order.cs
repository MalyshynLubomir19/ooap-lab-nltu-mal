using System;
using System.Collections.Generic;
using System.Text;

namespace Lab4_Bridge
{
    // АБСТРАКЦІЯ (Abstraction) - замовлення покупця.
    // Інтерфейс визначається потребами клієнта: додати позицію, отримати ціну.
    // Як рахуються ціна одиниці та доставка - вирішує реалізація (calculator),
    // на яку посилається замовлення. Це посилання і є «міст».
    class Order
    {
        protected ICalculatorImpl calculator;
        protected readonly List<ItemInBOX> items = new List<ItemInBOX>();

        public string Number { get; private set; }

        public Order(string number, ICalculatorImpl calculator)
        {
            Number = number;
            this.calculator = calculator;
        }

        public ICalculatorImpl Calculator
        {
            get { return calculator; }
        }

        public int ItemsCount
        {
            get { return items.Count; }
        }

        // Зміна реалізації під час роботи - ціни перераховуються
        public void SetCalculator(ICalculatorImpl newCalculator)
        {
            calculator = newCalculator;
            foreach (ItemInBOX item in items)
                item.SetPrice(calculator.GetUnitPrice(item.Id, item.Quantity));
        }

        public bool AddItem(string id, int quantity)
        {
            if (!PriceList.Contains(id) || quantity <= 0)
                return false;

            ItemInBOX existing = Find(id);
            if (existing != null)
            {
                existing.AddQuantity(quantity);
                existing.SetPrice(calculator.GetUnitPrice(id, existing.Quantity));
            }
            else
            {
                items.Add(new ItemInBOX(id, quantity, calculator.GetUnitPrice(id, quantity)));
            }
            return true;
        }

        public bool RemoveItem(string id)
        {
            ItemInBOX item = Find(id);
            if (item == null)
                return false;
            items.Remove(item);
            return true;
        }

        public int GetTotalQuantity()
        {
            int total = 0;
            foreach (ItemInBOX item in items)
                total += item.Quantity;
            return total;
        }

        public decimal GetGoodsSum()
        {
            decimal sum = 0;
            foreach (ItemInBOX item in items)
                sum += item.Total;
            return sum;
        }

        // Точки розширення для уточнених абстракцій
        public virtual string OrderType
        {
            get { return "звичайне"; }
        }

        public virtual decimal GetDiscount()
        {
            return 0;
        }

        public virtual decimal GetDeliveryPrice()
        {
            return calculator.GetDeliveryPrice(GetGoodsSum() - GetDiscount(), GetTotalQuantity());
        }

        // Ціна всього замовлення
        public decimal GetTotalPrice()
        {
            return GetGoodsSum() - GetDiscount() + GetDeliveryPrice();
        }

        public string GetReceipt()
        {
            StringBuilder s = new StringBuilder();
            s.AppendLine("Замовлення " + Number + " (" + OrderType + ", калькулятор: " + calculator.Name + ")");
            s.AppendLine("  " + "Код".PadRight(6) + "Товар".PadRight(18) + "К-сть".PadLeft(6) + "Ціна".PadLeft(10) + "Сума".PadLeft(11));
            foreach (ItemInBOX item in items)
            {
                s.AppendLine("  " + item.Id.PadRight(6) + PriceList.GetName(item.Id).PadRight(18)
                    + item.Quantity.ToString().PadLeft(6) + item.Price.ToString("0.00").PadLeft(10)
                    + item.Total.ToString("0.00").PadLeft(11));
            }
            s.AppendLine("  " + "Товари:".PadRight(40) + GetGoodsSum().ToString("0.00").PadLeft(11));
            if (GetDiscount() > 0)
                s.AppendLine("  " + "Знижка:".PadRight(40) + ("-" + GetDiscount().ToString("0.00")).PadLeft(11));
            s.AppendLine("  " + "Доставка:".PadRight(40) + GetDeliveryPrice().ToString("0.00").PadLeft(11));
            s.AppendLine("    (" + calculator.DeliveryDescription + ")");
            s.Append("  " + "ДО СПЛАТИ:".PadRight(40) + GetTotalPrice().ToString("0.00").PadLeft(11));
            return s.ToString();
        }

        private ItemInBOX Find(string id)
        {
            foreach (ItemInBOX item in items)
            {
                if (item.Id == id)
                    return item;
            }
            return null;
        }
    }
}
