using Kofi.Catalog.Contracts.Events;
using Kofi.Search.Index;
using Microsoft.Extensions.Logging;

namespace Kofi.Search.EventHandlers;

public static class IndexProductOnProductChangedHandler
{
    public static async Task Handle(ProductChangedIntegrationEvent changed, ProductIndex index, ILogger logger,
        CancellationToken ct)
    {
        if (!await index.Put(changed, ct))
        {
            logger.LogInformation("Product {ProductId} version {Version} is older than the indexed one; skipped",
                changed.ProductId, changed.Version);
        }
    }
}
