using System;
using System.Collections.Generic;

namespace Lab4_Bridge
{
    // Довідник товарів магазину: код -> назва і базова (роздрібна) ціна
    static class PriceList
    {
        private static readonly Dictionary<string, string> names = new Dictionary<string, string>
        {
            { "P-01", "Ручка кулькова" },
            { "N-02", "Зошит 48 арк." },
            { "M-03", "Маркер" },
            { "C-04", "Калькулятор" },
            { "B-05", "Рюкзак шкільний" }
        };

        private static readonly Dictionary<string, decimal> prices = new Dictionary<string, decimal>
        {
            { "P-01", 25m },
            { "N-02", 38m },
            { "M-03", 45m },
            { "C-04", 520m },
            { "B-05", 1450m }
        };

        public static bool Contains(string id)
        {
            return prices.ContainsKey(id);
        }

        public static decimal GetBasePrice(string id)
        {
            return prices[id];
        }

        public static string GetName(string id)
        {
            string name;
            if (names.TryGetValue(id, out name))
                return name;
            return "?";
        }
    }
}
