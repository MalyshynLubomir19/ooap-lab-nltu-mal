using System;

namespace Lab2_Builder
{
    // Абстрактний будівельник (Builder).
    // Визначає кроки, з яких складається пакування будь-якого набору.
    abstract class GiftSetBuilder
    {
        public const int NominalWeight = 1000;   // номінальна вага набору, г
        public const int Tolerance = 20;         // допустиме відхилення, г

        protected GiftSet Set { get; private set; }
        protected PriceList Prices { get; private set; }

        protected GiftSetBuilder(PriceList prices)
        {
            Prices = prices;
        }

        public abstract string SetName { get; }

        public void CreateNewSet()
        {
            Set = new GiftSet();
            Set.Name = SetName;
        }

        public GiftSet GetGiftSet()
        {
            return Set;
        }

        // Кроки пакування - кожен набір реалізує їх по-своєму
        public abstract void AddLollipops();
        public abstract void AddChocolates();
        public abstract void AddWafers();
        public abstract void AddDragee();
        public abstract void SetPackaging();

        // Спільний для всіх наборів крок - розрахунок ціни
        public void CalculatePrice()
        {
            decimal price = Set.BoxPrice;
            foreach (SweetType type in Set.GetSweetTypes())
            {
                price += Set.GetWeight(type) / 1000m * Prices.GetPrice(type);
            }
            Set.Price = Math.Round(price, 2);
        }
    }
}
