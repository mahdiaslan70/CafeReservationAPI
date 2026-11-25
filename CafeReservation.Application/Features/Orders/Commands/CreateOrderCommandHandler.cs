using CafeReservation.Application.Common.Interfaces.Orders;
using CafeReservation.Domain.Entities;
using CafeReservation.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CafeReservation.Application.Features.Orders.Commands
{

    public record CreateOrderCommand(
        Guid UserId,
        IReadOnlyList<CreateOrderItemRequest> Items) : IRequest<Guid>;
    public record CreateOrderItemRequest(int MenuItemId, int Quantity);



    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {

        private readonly IOrdersRepository _orderRepository;
        private readonly IMenuItemRepository _menuItemRepository;

        public CreateOrderCommandHandler(IOrdersRepository orderRepository,
            IMenuItemRepository menuItemRepository)
        {
            _orderRepository = orderRepository;
            _menuItemRepository = menuItemRepository;
        }
        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var ids = request.Items.Select(i => i.MenuItemId).ToList();
            var items = (await _menuItemRepository.GetByIdsAsync(ids, cancellationToken)).ToDictionary(i => i.Id);
            var order = Order.Create(request.UserId);

            foreach (var item in request.Items)
            {
                if (!items.TryGetValue(item.MenuItemId, out var menuItem))
                    throw new KeyNotFoundException($"Menu item with id {item.MenuItemId} was not found!");

                order.AddItem(menuItem.Id, item.Quantity, menuItem.Price);
            }

            _orderRepository.Add(order);
            await _orderRepository.SaveChangesAsync(cancellationToken);

            return order.Id;
        }
    }


}
