namespace CafeReservation.WebAPI.Contracts
{
    public record CreateOrderRequest(
        IReadOnlyList<
            Application.Features.Orders.Commands.CreateOrderItemRequest> Items);
    
}
