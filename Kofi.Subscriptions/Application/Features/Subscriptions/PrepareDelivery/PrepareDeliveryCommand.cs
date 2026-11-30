namespace Kofi.Subscriptions.Application.Features.Subscriptions.PrepareDelivery;

public record PrepareDeliveryCommand
{
    public Guid SubscriptionId { get; init; }
    public Guid DeliveryId { get; init; }
}
