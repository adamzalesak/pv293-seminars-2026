namespace Kofi.Subscriptions.Application.Features.Subscriptions.AddDeliveryExtra;

public record AddDeliveryExtraCommand
{
    public Guid SubscriptionId { get; init; }
    public Guid DeliveryId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
}
