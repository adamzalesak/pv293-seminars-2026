using Kofi.Catalog.Contracts.Events;
using Kofi.Warehouse.Contracts.Events;
using Kofi.Warehouse.Domain.Products;
using Marten;

namespace Kofi.Warehouse.Application.EventHandlers;

// A new product starts with an empty shelf; the goods come with a restock.
public static class CreateStockItemOnProductCreatedHandler
{
    public static async Task<StockLevelChangedIntegrationEvent?> Handle(ProductCreatedIntegrationEvent created, IDocumentSession session, CancellationToken ct)
    {
        // The same event may arrive again.
        if (await session.Events.FetchStreamStateAsync(created.ProductId, ct) != null)
        {
            return null;
        }

        session.Events.StartStream<Product>(created.ProductId,
            new StockCounted(created.ProductId, 0, 0, Product.DefaultShelfLocation));
        return new StockLevelChangedIntegrationEvent(created.ProductId, 0, 1);
    }
}
