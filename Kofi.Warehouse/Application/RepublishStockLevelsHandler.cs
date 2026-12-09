using Kofi.Warehouse.Contracts.Commands;
using Kofi.Warehouse.Contracts.Events;
using Kofi.Warehouse.Domain.Products;
using Marten;
using Wolverine;

namespace Kofi.Warehouse.Application;

// Sends the current level of every product again, with the version its
// stream has reached: a reader that starts empty fills up, one that already
// has the level keeps it.
public static class RepublishStockLevelsHandler
{
    public static async Task<OutgoingMessages> Handle(RepublishStockLevels command, IQuerySession session,
        CancellationToken ct)
    {
        var levels = new OutgoingMessages();
        foreach (var product in await session.Query<Product>().ToListAsync(ct))
        {
            var stream = await session.Events.FetchStreamStateAsync(product.Id, ct);
            levels.Add(new StockLevelChangedIntegrationEvent(product.Id, product.StockQuantity, stream!.Version));
        }

        return levels;
    }
}
