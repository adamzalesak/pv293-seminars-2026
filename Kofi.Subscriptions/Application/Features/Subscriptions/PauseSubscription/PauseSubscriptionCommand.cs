namespace Kofi.Subscriptions.Application.Features.Subscriptions.PauseSubscription;

public record PauseSubscriptionCommand
{
    public Guid Id { get; init; }
}
