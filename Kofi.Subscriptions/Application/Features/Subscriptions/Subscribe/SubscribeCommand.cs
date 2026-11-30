namespace Kofi.Subscriptions.Application.Features.Subscriptions.Subscribe;

public record SubscribeCommand
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public int IntervalDays { get; init; }
    public DateOnly FirstDeliveryOn { get; init; }
}
