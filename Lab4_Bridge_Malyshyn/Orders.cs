using System;

namespace Lab4_Bridge
{
    // УТОЧНЕНІ АБСТРАКЦІЇ (RefinedAbstraction).
    // Працюють з будь-яким калькулятором, бо звертаються до нього через ICalculatorImpl.

    // Термінове замовлення: доставка за тарифом калькулятора ×2 + 100 грн
    class ExpressOrder : Order
    {
        public ExpressOrder(string number, ICalculatorImpl calculator)
            : base(number, calculator)
        {
        }

        public override string OrderType
        {
            get { return "термінове"; }
        }

        public override decimal GetDeliveryPrice()
        {
            return base.GetDeliveryPrice() * 2 + 100m;
        }
    }

    // Замовлення з промокодом: знижка 10% на товари
    class PromoOrder : Order
    {
        private const decimal DiscountPercent = 10m;

        public string PromoCode { get; private set; }

        public PromoOrder(string number, ICalculatorImpl calculator, string promoCode)
            : base(number, calculator)
        {
            PromoCode = promoCode;
        }

        public override string OrderType
        {
            get { return "промокод " + PromoCode + ", -" + DiscountPercent + "%"; }
        }

        public override decimal GetDiscount()
        {
            return Math.Round(GetGoodsSum() * DiscountPercent / 100m, 2);
        }
    }
}
