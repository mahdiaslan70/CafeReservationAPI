using CafeReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CafeReservation.Application.Common.Interfaces.Orders
{
    public interface IOrdersRepository
    {
        public void Add(Order order);
        public Task<IEnumerable<Order>> GetAllOrders();
        public Task<Order> GetOrderById(Guid orderId);
        public Task<Order> GetOrderByUserId(Guid userId);
        public Task SaveChangesAsync(CancellationToken cancellationToken);

    }
}
