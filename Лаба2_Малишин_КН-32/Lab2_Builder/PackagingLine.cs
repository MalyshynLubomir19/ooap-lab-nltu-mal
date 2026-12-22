using System;
using System.Collections.Generic;

namespace Lab2_Builder
{
    // Директор (Director) - фасувальна лінія.
    // Знає порядок кроків пакування, але не знає, з чого складається конкретний набір.
    class PackagingLine
    {
        private GiftSetBuilder builder;

        public void SetBuilder(GiftSetBuilder newBuilder)
        {
            builder = newBuilder;
        }

        public void PackGiftSet()
        {
            builder.CreateNewSet();
            builder.AddLollipops();
            builder.AddChocolates();
            builder.AddWafers();
            builder.AddDragee();
            builder.SetPackaging();
            builder.CalculatePrice();
        }

        public GiftSet GetGiftSet()
        {
            GiftSet set = builder.GetGiftSet();
            int deviation = Math.Abs(set.TotalWeight - GiftSetBuilder.NominalWeight);
            if (deviation > GiftSetBuilder.Tolerance)
                Console.WriteLine("  УВАГА: вага набору відхиляється від норми на " + deviation + " г!");
            return set;
        }
    }
}
