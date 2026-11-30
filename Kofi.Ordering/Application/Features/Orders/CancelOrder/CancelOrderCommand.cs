namespace Kofi.Ordering.Application.Features.Orders.CancelOrder;

public record CancelOrderCommand
{
    public Guid Id { get; init; }
}
