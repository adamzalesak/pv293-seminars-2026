using Kofi.Catalog.Persistence;
using Kofi.Subscriptions.Contracts.Events;

namespace Kofi.Catalog.EventHandlers;

public static class EndSubscriptionOnSubscriptionCancelledHandler
{
    public static Task Handle(SubscriptionCancelledIntegrationEvent cancelled, CatalogDbContext db, CancellationToken ct) =>
        ProductSubscriptionCopy.Apply(db, cancelled.SubscriptionId, cancelled.Current, ct);
}
