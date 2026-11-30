using Kofi.Subscriptions.Application.Persistence;
using Kofi.Subscriptions.Contracts.Events;
using Kofi.Subscriptions.Domain.Subscriptions;

namespace Kofi.Subscriptions.Application.EventHandlers;

public static class PublishSubscriptionActivatedHandler
{
    public static async Task<SubscriptionActivatedIntegrationEvent> Handle(SubscriptionActivated activated,
        SubscriptionsDbContext db, CancellationToken ct) =>
        new(activated.SubscriptionId, activated.CustomerId, activated.ProductId, activated.ActivatedAt,
            await PublishedState.Of(db, activated.SubscriptionId, ct));
}
