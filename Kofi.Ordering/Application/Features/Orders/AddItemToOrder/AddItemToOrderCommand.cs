namespace Kofi.Ordering.Application.Features.Orders.AddItemToOrder;

public record AddItemToOrderCommand
{
    public Guid OrderId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
}
