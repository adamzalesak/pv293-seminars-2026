namespace Kofi.Subscriptions.Application.Features.Subscriptions.CancelSubscription;

public record CancelSubscriptionCommand
{
    public Guid Id { get; init; }
}
