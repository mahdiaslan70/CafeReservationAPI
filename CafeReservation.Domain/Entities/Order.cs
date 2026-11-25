using System;
using System.Collections.Generic;
using System.Text;

namespace CafeReservation.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public DateTime OrderedAtUtc { get; private set; }
        public bool IsProcessed { get; private set; } = false;
        public decimal TotalPrice => _items.Sum(i => i.UnitPrice * i.Quantity);

        private readonly List<OrderItem> _items = new();
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();


        private Order()
        {

        }

        public static Order Create(Guid userId)
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                OrderedAtUtc = DateTime.UtcNow
            };

            return order;
        }

        public void AddItem(int menuItemId, int quantity, decimal unitPrice)
        {
            if (IsProcessed)
                throw new InvalidOperationException("Cannot change a processed order!");

            var existing = _items.FirstOrDefault(i => i.MenuItemId == menuItemId);
            if (existing is not null)
                existing.IncreaseQuantity(quantity);
            else
                _items.Add(new OrderItem(menuItemId, quantity, unitPrice));
        }

        public void MarkAsProcessed()
        {
            if (IsProcessed) throw new InvalidOperationException("Order is processed already!");
            if (_items.Count == 0) throw new InvalidOperationException("Can not process an empty order!");
            IsProcessed = true;
        }


    }
}
