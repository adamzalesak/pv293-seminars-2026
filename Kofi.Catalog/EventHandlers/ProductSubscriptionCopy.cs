using Kofi.Catalog.Features;
using Kofi.Catalog.Persistence;
using Kofi.Subscriptions.Contracts.Events;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Kofi.Catalog.EventHandlers;

// Every subscription event carries the subscription's whole state and its
// version, so any of them can bring the copy up to date. The events of one
// subscription arrive in order (the host partitions them by subscription);
// the version still guards against the same event delivered twice.
internal static class ProductSubscriptionCopy
{
    public static async Task<OutgoingMessages> Apply(CatalogDbContext db, Guid subscriptionId, SubscriptionState state,
        CancellationToken ct)
    {
        var copy = await db.ProductSubscriptions.FirstOrDefaultAsync(s => s.SubscriptionId == subscriptionId, ct);
        var previousProductId = copy?.ProductId;
        if (copy is null)
        {
            copy = new ProductSubscription { SubscriptionId = subscriptionId };
            db.ProductSubscriptions.Add(copy);
        }
        else if (copy.Version >= state.Version)
        {
            return [];
        }

        copy.ProductId = state.ProductId;
        copy.IsActive = state.IsRunning;
        copy.Version = state.Version;

        // The count of every product the subscription left or joined changes,
        // and with it the product's snapshot.
        var changed = new OutgoingMessages();
        foreach (var productId in new[] { previousProductId, copy.ProductId }.OfType<Guid>().Distinct())
        {
            var product = await db.Products.FindAsync([productId], ct);
            if (product is null)
            {
                continue;
            }

            var count = await db.ProductSubscriptions.CountAsync(
                s => s.ProductId == productId && s.IsActive && s.SubscriptionId != subscriptionId, ct);
            count += copy.ProductId == productId && copy.IsActive ? 1 : 0;
            if (product.ActiveSubscriptionCount != count)
            {
                product.ActiveSubscriptionCount = count;
                changed.Add(product.Changed());
            }
        }

        return changed;
    }
}
