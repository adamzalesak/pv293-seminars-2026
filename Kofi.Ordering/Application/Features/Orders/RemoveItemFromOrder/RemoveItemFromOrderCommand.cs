namespace Kofi.Ordering.Application.Features.Orders.RemoveItemFromOrder;

public record RemoveItemFromOrderCommand
{
    public Guid OrderId { get; init; }
    public Guid OrderItemId { get; init; }
}
