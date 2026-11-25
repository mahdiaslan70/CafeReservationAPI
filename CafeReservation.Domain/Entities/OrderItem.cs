using System;
using System.Collections.Generic;
using System.Text;

namespace CafeReservation.Domain.Entities
{
    public class OrderItem
    {
        public int Id { get; private set; }
        public Guid OrderId { get; private set; }
        public int MenuItemId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }


        private OrderItem() { }  // for EF Core

        internal OrderItem(int menuItemId, int quantity, decimal unitPrice)
        {
            if (menuItemId <= 0)
                throw new ArgumentOutOfRangeException(nameof(menuItemId));
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive!");
            if (unitPrice < 0)
                throw new ArgumentOutOfRangeException(nameof(unitPrice), "Price can not be negative!");

            MenuItemId = menuItemId;
            Quantity = quantity > 0 ? quantity : 1;
            UnitPrice = unitPrice;
        }

        internal void IncreaseQuantity(int amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(IncreaseQuantity), "Quantity must be positive!");

            Quantity += amount;
        }

    }


}
