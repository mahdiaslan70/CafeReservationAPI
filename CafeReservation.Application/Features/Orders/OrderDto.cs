using System;
using System.Collections.Generic;
using System.Text;

namespace CafeReservation.Application.Features.Orders
{
    public record OrderDto(
        Guid Id,
        DateTime OrderedAtUtc,
        bool IsProcessed,
        decimal TotalPrice,
        IReadOnlyList<OrderItemDto> Items);
}
