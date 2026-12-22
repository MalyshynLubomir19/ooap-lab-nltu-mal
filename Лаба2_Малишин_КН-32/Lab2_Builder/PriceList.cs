using System;
using System.Collections.Generic;

namespace Lab2_Builder
{
    // Види солодощів, що входять до подарункових наборів
    enum SweetType
    {
        Lollipops,    // льодяники
        Chocolates,   // шоколадні цукерки
        Wafers,       // вафлі
        Dragee        // драже
    }

    // Ціни за кілограм кожного виду солодощів.
    // Задаються оператором при запуску програми.
    class PriceList
    {
        private Dictionary<SweetType, decimal> pricePerKg = new Dictionary<SweetType, decimal>();

        public void SetPrice(SweetType type, decimal price)
        {
            pricePerKg[type] = price;
        }

        public decimal GetPrice(SweetType type)
        {
            return pricePerKg[type];
        }

        public static string GetName(SweetType type)
        {
            switch (type)
            {
                case SweetType.Lollipops: return "льодяники";
                case SweetType.Chocolates: return "шоколадні цукерки";
                case SweetType.Wafers: return "вафлі";
                default: return "драже";
            }
        }
    }
}
