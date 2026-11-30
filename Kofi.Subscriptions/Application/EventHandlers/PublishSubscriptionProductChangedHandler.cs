using Kofi.Subscriptions.Application.Persistence;
using Kofi.Subscriptions.Contracts.Events;
using Kofi.Subscriptions.Domain.Subscriptions;

namespace Kofi.Subscriptions.Application.EventHandlers;

public static class PublishSubscriptionProductChangedHandler
{
    public static async Task<SubscriptionProductChangedIntegrationEvent> Handle(SubscriptionProductChanged changed,
        SubscriptionsDbContext db, CancellationToken ct) =>
        new(changed.SubscriptionId, changed.ProductId, await PublishedState.Of(db, changed.SubscriptionId, ct));
}
