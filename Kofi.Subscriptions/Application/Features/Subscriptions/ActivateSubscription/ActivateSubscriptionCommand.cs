namespace Kofi.Subscriptions.Application.Features.Subscriptions.ActivateSubscription;

public record ActivateSubscriptionCommand
{
    public Guid Id { get; init; }
}
