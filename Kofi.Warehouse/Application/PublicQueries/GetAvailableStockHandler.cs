using Kofi.Warehouse.Contracts.Queries;
using Kofi.Warehouse.Domain.Products;
using Marten;

namespace Kofi.Warehouse.Application.PublicQueries;

// Reads the snapshot that Marten keeps next to every stream, in the same
// transaction as its events.
public static class GetAvailableStockHandler
{
    public static async Task<AvailableStock> Handle(GetAvailableStock query, IQuerySession session, CancellationToken ct) =>
        new((await session.LoadManyAsync<Product>(ct, query.ProductIds.Distinct())).ToDictionary(p => p.Id, p => p.StockQuantity));
}
