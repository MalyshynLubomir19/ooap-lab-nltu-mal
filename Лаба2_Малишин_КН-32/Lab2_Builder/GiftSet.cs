using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2_Builder
{
    // Продукт (Product) - подарунковий набір цукерок
    class GiftSet
    {
        private Dictionary<SweetType, int> weights = new Dictionary<SweetType, int>();  // вага в грамах

        public string Name { get; set; }
        public string Category { get; set; }
        public string Box { get; set; }
        public decimal BoxPrice { get; set; }
        public decimal Price { get; set; }

        public void AddSweets(SweetType type, int grams)
        {
            weights[type] = grams;
        }

        public int GetWeight(SweetType type)
        {
            if (weights.ContainsKey(type))
                return weights[type];
            return 0;
        }

        public IEnumerable<SweetType> GetSweetTypes()
        {
            return weights.Keys;
        }

        public int TotalWeight
        {
            get
            {
                int total = 0;
                foreach (int w in weights.Values)
                    total += w;
                return total;
            }
        }

        public override string ToString()
        {
            StringBuilder s = new StringBuilder();
            s.AppendLine("Подарунковий набір \"" + Name + "\" (" + Category + ")");
            foreach (KeyValuePair<SweetType, int> item in weights)
            {
                s.AppendLine("  " + (PriceList.GetName(item.Key) + ":").PadRight(20) + item.Value + " г");
            }
            s.AppendLine("  " + "загальна вага:".PadRight(20) + TotalWeight + " г");
            s.AppendLine("  " + "упаковка:".PadRight(20) + Box);
            s.AppendLine("  " + "ціна:".PadRight(20) + Price.ToString("0.00") + " грн");
            return s.ToString();
        }
    }
}
