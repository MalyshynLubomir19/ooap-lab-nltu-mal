using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Lab2_Builder
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Фасувальний цех: запуск системи пакування ===");
            Console.WriteLine("Введіть ціну за 1 кг (грн) або натисніть Enter для значення за замовчуванням.");

            PriceList prices = new PriceList();
            prices.SetPrice(SweetType.Lollipops, ReadPrice("льодяники", 140));
            prices.SetPrice(SweetType.Chocolates, ReadPrice("шоколадні цукерки", 420));
            prices.SetPrice(SweetType.Wafers, ReadPrice("вафлі", 180));
            prices.SetPrice(SweetType.Dragee, ReadPrice("драже", 240));
            Console.WriteLine();

            List<GiftSetBuilder> builders = new List<GiftSetBuilder>();
            builders.Add(new LasunkaBuilder(prices));
            builders.Add(new NamynaikoBuilder(prices));
            builders.Add(new PanKotskyiBuilder(prices));

            PackagingLine line = new PackagingLine();

            while (true)
            {
                Console.WriteLine("Оберіть набір для пакування:");
                for (int i = 0; i < builders.Count; i++)
                    Console.WriteLine("  " + (i + 1) + " - \"" + builders[i].SetName + "\"");
                Console.WriteLine("  4 - запакувати всі набори");
                Console.WriteLine("  0 - вихід");
                Console.Write("Ваш вибір: ");

                string input = Console.ReadLine();
                if (input == null)
                    break;
                input = input.Trim();
                if (Console.IsInputRedirected) Console.WriteLine(input);
                Console.WriteLine();

                if (input == "0")
                    break;

                if (input == "4")
                {
                    foreach (GiftSetBuilder b in builders)
                        Pack(line, b);
                    continue;
                }

                int choice;
                if (int.TryParse(input, out choice) && choice >= 1 && choice <= builders.Count)
                    Pack(line, builders[choice - 1]);
                else
                    Console.WriteLine("Невірний вибір, спробуйте ще раз.\n");
            }

            Console.WriteLine("Роботу фасувальної лінії завершено.");
        }

        static void Pack(PackagingLine line, GiftSetBuilder builder)
        {
            line.SetBuilder(builder);
            line.PackGiftSet();
            GiftSet set = line.GetGiftSet();
            Console.WriteLine(set);
        }

        static decimal ReadPrice(string name, decimal defaultPrice)
        {
            while (true)
            {
                Console.Write("  " + (name + ":").PadRight(20) + "[" + defaultPrice + "] ");
                string s = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(s))
                {
                    if (s != null && Console.IsInputRedirected) Console.WriteLine();
                    return defaultPrice;
                }

                decimal price;
                s = s.Trim().Replace(',', '.');
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out price) && price > 0)
                {
                    if (Console.IsInputRedirected) Console.WriteLine(s);
                    return price;
                }
                Console.WriteLine("  Ціна має бути додатним числом.");
            }
        }
    }
}
