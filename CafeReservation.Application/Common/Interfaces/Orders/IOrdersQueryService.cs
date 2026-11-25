using CafeReservation.Application.Features.Orders;
using CafeReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CafeReservation.Application.Common.Interfaces.Orders
{
    public interface IOrdersQueryService
    {
        public Task<OrderDto> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken);
        public Task<IReadOnlyList<OrderDto>> GetOrdersByDateAsync(
            DateTime fromUtc, DateTime toUtc, int page,int pageSize,CancellationToken cancellationToken);
    }
}
