using Kofi.Search.Index;
using Kofi.Warehouse.Contracts.Events;
using Microsoft.Extensions.Logging;

namespace Kofi.Search.EventHandlers;

public static class IndexStockOnStockLevelChangedHandler
{
    public static async Task Handle(StockLevelChangedIntegrationEvent changed, ProductIndex index, ILogger logger,
        CancellationToken ct)
    {
        if (!await index.PutStock(changed, ct))
        {
            logger.LogInformation("Stock of {ProductId} version {Version} is older than the indexed one; skipped",
                changed.ProductId, changed.Version);
        }
    }
}
