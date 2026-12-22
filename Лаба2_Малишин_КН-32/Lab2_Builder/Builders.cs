using System;

namespace Lab2_Builder
{
    // Конкретні будівельники (ConcreteBuilder) - по одному на кожен набір.
    // Вага всіх наборів близько 1 кг, але склад різний.

    class LasunkaBuilder : GiftSetBuilder
    {
        public LasunkaBuilder(PriceList prices) : base(prices) { }

        public override string SetName { get { return "Ласунка"; } }

        public override void AddLollipops() { Set.AddSweets(SweetType.Lollipops, 400); }
        public override void AddChocolates() { Set.AddSweets(SweetType.Chocolates, 150); }
        public override void AddWafers() { Set.AddSweets(SweetType.Wafers, 200); }
        public override void AddDragee() { Set.AddSweets(SweetType.Dragee, 250); }

        public override void SetPackaging()
        {
            Set.Category = "економічний";
            Set.Box = "поліетиленовий пакет";
            Set.BoxPrice = 8;
        }
    }

    class NamynaikoBuilder : GiftSetBuilder
    {
        public NamynaikoBuilder(PriceList prices) : base(prices) { }

        public override string SetName { get { return "Наминайко"; } }

        public override void AddLollipops() { Set.AddSweets(SweetType.Lollipops, 250); }
        public override void AddChocolates() { Set.AddSweets(SweetType.Chocolates, 350); }
        public override void AddWafers() { Set.AddSweets(SweetType.Wafers, 220); }
        public override void AddDragee() { Set.AddSweets(SweetType.Dragee, 185); }

        public override void SetPackaging()
        {
            Set.Category = "стандартний";
            Set.Box = "картонна коробка";
            Set.BoxPrice = 25;
        }
    }

    class PanKotskyiBuilder : GiftSetBuilder
    {
        public PanKotskyiBuilder(PriceList prices) : base(prices) { }

        public override string SetName { get { return "Пан Коцький"; } }

        public override void AddLollipops() { Set.AddSweets(SweetType.Lollipops, 120); }
        public override void AddChocolates() { Set.AddSweets(SweetType.Chocolates, 520); }
        public override void AddWafers() { Set.AddSweets(SweetType.Wafers, 190); }
        public override void AddDragee() { Set.AddSweets(SweetType.Dragee, 180); }

        public override void SetPackaging()
        {
            Set.Category = "екстра";
            Set.Box = "подарункова бляшанка";
            Set.BoxPrice = 60;
        }
    }
}
