namespace Kofi.Subscriptions.Application.Features.Subscriptions.RemoveDeliveryExtra;

public record RemoveDeliveryExtraCommand
{
    public Guid SubscriptionId { get; init; }
    public Guid DeliveryId { get; init; }
    public Guid ProductId { get; init; }
}
