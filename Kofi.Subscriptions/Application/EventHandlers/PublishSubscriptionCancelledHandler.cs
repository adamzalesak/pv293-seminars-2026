using Kofi.Subscriptions.Application.Persistence;
using Kofi.Subscriptions.Contracts.Events;
using Kofi.Subscriptions.Domain.Subscriptions;

namespace Kofi.Subscriptions.Application.EventHandlers;

public static class PublishSubscriptionCancelledHandler
{
    public static async Task<SubscriptionCancelledIntegrationEvent> Handle(SubscriptionCancelled cancelled,
        SubscriptionsDbContext db, CancellationToken ct) =>
        new(cancelled.SubscriptionId, cancelled.CancelledAt, await PublishedState.Of(db, cancelled.SubscriptionId, ct));
}
