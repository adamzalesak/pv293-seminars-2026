using Kofi.Common.Abstractions;
using Kofi.Warehouse.Domain.Products;
using Marten;

namespace Kofi.Warehouse.Application.Features.Products.GetStock;

// Reads the snapshot Marten keeps next to every stream; the warehouse knows
// products by id, their names are Catalog's.
public static class GetStockHandler
{
    public static async Task<StockResponse> Handle(GetStockQuery query, IQuerySession session, CancellationToken ct)
    {
        var products = query.Id is { } id
            ? [await session.LoadAsync<Product>(id, ct) ?? throw new NotFoundException("Product stock not found")]
            : await session.Query<Product>().OrderBy(p => p.ShelfLocation).ToListAsync(ct);

        return new StockResponse
        {
            Items = products
                .Select(p => new StockItem { ProductId = p.Id, StockQuantity = p.StockQuantity, ShelfLocation = p.ShelfLocation })
                .ToList(),
        };
    }
}
