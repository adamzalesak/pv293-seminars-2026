using Kofi.Catalog.Persistence;
using Kofi.Subscriptions.Contracts.Events;
using Wolverine;

namespace Kofi.Catalog.EventHandlers;

public static class EndSubscriptionOnSubscriptionCancelledHandler
{
    public static Task<OutgoingMessages> Handle(SubscriptionCancelledIntegrationEvent cancelled, CatalogDbContext db,
        CancellationToken ct) =>
        ProductSubscriptionCopy.Apply(db, cancelled.SubscriptionId, cancelled.Current, ct);
}
