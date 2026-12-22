using System;
using System.Text;

namespace Lab4_Bridge
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            ICalculatorImpl retail = new RetailCalculator();
            ICalculatorImpl wholesale = new WholesaleCalculator();

            Console.WriteLine("=== 1. Звичайне замовлення, роздрібний калькулятор ===");
            Order order1 = new Order("№1001", retail);
            order1.AddItem("P-01", 10);
            order1.AddItem("N-02", 12);
            order1.AddItem("C-04", 1);
            order1.AddItem("P-01", 5);          // той самий товар ще раз - кількість додається
            Console.WriteLine(order1.GetReceipt());
            Console.WriteLine();

            Console.WriteLine("=== 2. Те саме замовлення переводимо на оптовий калькулятор ===");
            Console.WriteLine("(клас Order не змінюється - підміняється лише реалізація)");
            order1.SetCalculator(wholesale);
            Console.WriteLine(order1.GetReceipt());
            Console.WriteLine();

            Console.WriteLine("=== 3. Оптове замовлення великої партії ===");
            Order order2 = new Order("№1002", wholesale);
            order2.AddItem("N-02", 300);        // від 50 шт - знижка 20%
            order2.AddItem("P-01", 40);         // менше 50 шт - знижка 15%
            order2.AddItem("B-05", 6);
            Console.WriteLine(order2.GetReceipt());
            Console.WriteLine();

            Console.WriteLine("=== 4. Термінове замовлення (роздріб) ===");
            Order order3 = new ExpressOrder("№1003", retail);
            order3.AddItem("M-03", 4);
            order3.AddItem("N-02", 5);
            Console.WriteLine(order3.GetReceipt());
            Console.WriteLine();

            Console.WriteLine("=== 5. Замовлення з промокодом (опт) ===");
            Order order4 = new PromoOrder("№1004", wholesale, "SCHOOL10");
            order4.AddItem("B-05", 10);
            order4.AddItem("C-04", 20);
            Console.WriteLine(order4.GetReceipt());
            Console.WriteLine();

            Console.WriteLine("=== 6. Помилки введення ===");
            Console.WriteLine("  Додати товар X-99: " + (order3.AddItem("X-99", 1) ? "додано" : "такого товару немає"));
            Console.WriteLine("  Додати 0 шт. M-03: " + (order3.AddItem("M-03", 0) ? "додано" : "некоректна кількість"));
            Console.WriteLine("  Видалити C-04 із №1003: " + (order3.RemoveItem("C-04") ? "видалено" : "у замовленні немає"));
            Console.WriteLine();

            Console.WriteLine("=== 7. Один кошик - усі комбінації абстракції та реалізації ===");
            Order[] variants =
            {
                new Order("A", retail), new Order("B", wholesale),
                new ExpressOrder("C", retail), new ExpressOrder("D", wholesale),
                new PromoOrder("E", retail, "SCHOOL10"), new PromoOrder("F", wholesale, "SCHOOL10")
            };
            Console.WriteLine("  Кошик: 20 зошитів, 3 калькулятори, 1 рюкзак");
            Console.WriteLine("  " + "Тип замовлення".PadRight(28) + "Калькулятор".PadRight(13)
                + "Товари".PadLeft(10) + "Доставка".PadLeft(10) + "Разом".PadLeft(11));
            foreach (Order o in variants)
            {
                o.AddItem("N-02", 20);
                o.AddItem("C-04", 3);
                o.AddItem("B-05", 1);
                Console.WriteLine("  " + o.OrderType.PadRight(28) + o.Calculator.Name.PadRight(13)
                    + (o.GetGoodsSum() - o.GetDiscount()).ToString("0.00").PadLeft(10)
                    + o.GetDeliveryPrice().ToString("0.00").PadLeft(10)
                    + o.GetTotalPrice().ToString("0.00").PadLeft(11));
            }

            Console.WriteLine();
            Console.WriteLine("Натисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}
