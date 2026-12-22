using System;

namespace Lab4_Bridge
{
    // Позиція в кошику покупця: код товару, кількість і ціна за одиницю
    class ItemInBOX
    {
        public string Id { get; private set; }
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }

        public ItemInBOX(string id, int quantity, decimal price)
        {
            Id = id;
            Quantity = quantity;
            Price = price;
        }

        public decimal Total
        {
            get { return Quantity * Price; }
        }

        public void AddQuantity(int quantity)
        {
            Quantity += quantity;
        }

        public void SetPrice(decimal price)
        {
            Price = price;
        }
    }
}
