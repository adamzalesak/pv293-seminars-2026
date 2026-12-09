using Kofi.Catalog.Persistence;
using Kofi.Common.Demo;
using Kofi.Subscriptions.Contracts.Events;
using Microsoft.Extensions.Options;
using Wolverine;

namespace Kofi.Catalog.EventHandlers;

public static class RecordSubscriptionOnSubscriptionActivatedHandler
{
    public static async Task<OutgoingMessages> Handle(SubscriptionActivatedIntegrationEvent activated, CatalogDbContext db,
        IOptions<DemoOptions> demo, CancellationToken ct)
    {
        if (demo.Value.PopularityFails)
        {
            throw new InvalidOperationException("The popularity count is unavailable");
        }

        return await ProductSubscriptionCopy.Apply(db, activated.SubscriptionId, activated.Current, ct);
    }
}
