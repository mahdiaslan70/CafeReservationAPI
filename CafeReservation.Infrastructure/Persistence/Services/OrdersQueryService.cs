using CafeReservation.Application.Common.Interfaces.Orders;
using CafeReservation.Application.Features.MenuItems.Queries;
using CafeReservation.Application.Features.Orders;
using CafeReservation.Domain.Entities;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CafeReservation.Infrastructure.Persistence.Services
{
    public class OrdersQueryService : IOrdersQueryService
    {
        private readonly IDbConnection _dbConnection;

        public OrdersQueryService(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<OrderDto> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            string sql = """

                 SELECT
                 Id,
                 OrderedAtUtc,
                 IsProcessed
                 FROM Orders 
                 WHERE Id = @Id

                 SELECT 
                 oi.MenuItemId,
                 mi.Name AS MenuItemName,
                 oi.Quantity,
                 oi.UnitPrice 
                 FROM OrderItems oi JOIN MenuItems mi ON oi.MenuItemId = mi.Id
                 WHERE oi.OrderId = @Id

                """;
            using var multi = await _dbConnection.QueryMultipleAsync(
                new CommandDefinition(sql, new { Id = id },
                cancellationToken: cancellationToken));

            var header = await multi.ReadFirstOrDefaultAsync<OrderHeaderRow>();

            if (header is null) return null;

            var items = (await multi.ReadAsync<OrderItemDto>()).AsList();

            return
                new OrderDto
                (
                    header.id,
                    DateTime.SpecifyKind(header.OrderedAtUtc, DateTimeKind.Utc),
                    header.IsProcessed,
                    items.Sum(i => i.UnitPrice * i.Quantity),
                    items
                );

        }

        private sealed record OrderHeaderRow(Guid id, DateTime OrderedAtUtc, bool IsProcessed);

        public async Task<IReadOnlyList<OrderDto>> GetOrdersByDateAsync(DateTime fromUtc, DateTime toUtc,
            int page, int pageSize, CancellationToken cancellationToken)
        {
            string orderSql = """
                SELECT 
                Id,
                OrderedAtUtc,
                IsProcessed
                FROM Orders
                WHERE OrderedAtUtc >= @FromUtc 
                AND OrderedAtUtc < @ToUtc
                ORDER BY OrderedAtUtc DESC,Id
                OFFSET @OffSet ROWS 
                FETCH NEXT @PageSize ROWS ONLY;
                """;

            string itemsSql = """
                SELECT 
                oi.OrderId,
                oi.MenuItemId,
                mi.Name AS MenuItemName,
                oi.Quantity,
                oi.UnitPrice
                FROM OrderItems oi 
                JOIN MenuItems mi ON oi.MenuItemId = mi.Id 
                WHERE oi.OrderId IN @OrderIds;

                """;

            var orders = (await _dbConnection.QueryAsync<OrderRow>(
                new CommandDefinition(orderSql,
                new { FromUtc = fromUtc, ToUtc = toUtc, PageSize = pageSize, OffSet = (page - 1) * pageSize },
                cancellationToken: cancellationToken))).AsList();

            if (orders.Count == 0)
                return Array.Empty<OrderDto>();

            var itemRows = await _dbConnection.QueryAsync<ItemRow>(
                new CommandDefinition(itemsSql,
                new { OrderIds = orders.Select(o => o.Id).ToArray() },
                cancellationToken: cancellationToken));

            var itemsByOrderId = itemRows.ToLookup(i => i.OrderId);

            return orders.Select(o =>
            {
                var items = itemsByOrderId[o.Id]
                .Select(i => new OrderItemDto(
                    i.MenuItemId,
                    i.MenuItemName,
                    i.Quantity,
                    i.UnitPrice)).ToList();

                return new OrderDto(
                    o.Id,
                    DateTime.SpecifyKind(o.OrderedAtUtc, DateTimeKind.Utc),
                    o.IsProcessed,
                    items.Sum(i => i.UnitPrice * i.Quantity),
                    items);
            }).ToList();



        }

        private sealed record OrderRow(Guid Id, DateTime OrderedAtUtc, bool IsProcessed);
        private sealed record ItemRow(Guid OrderId, int MenuItemId, string MenuItemName, int Quantity, decimal UnitPrice);
    }
}
