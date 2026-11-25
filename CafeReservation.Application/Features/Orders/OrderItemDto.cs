using System;
using System.Collections.Generic;
using System.Text;

namespace CafeReservation.Application.Features.Orders
{
    public record OrderItemDto(
        int MenuItemId,
        string MenuItemName,
        int Quantity,
        decimal UnitPrice);
}
