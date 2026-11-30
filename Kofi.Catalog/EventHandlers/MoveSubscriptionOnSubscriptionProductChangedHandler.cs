using Kofi.Catalog.Persistence;
using Kofi.Subscriptions.Contracts.Events;

namespace Kofi.Catalog.EventHandlers;

public static class MoveSubscriptionOnSubscriptionProductChangedHandler
{
    public static Task Handle(SubscriptionProductChangedIntegrationEvent changed, CatalogDbContext db, CancellationToken ct) =>
        ProductSubscriptionCopy.Apply(db, changed.SubscriptionId, changed.Current, ct);
}
