using Kofi.Warehouse.Application.Persistence;
using Kofi.Warehouse.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Warehouse.Application.PublicQueries;

public static class GetAvailableStockHandler
{
    public static async Task<AvailableStock> Handle(GetAvailableStock query, WarehouseDbContext db, CancellationToken ct) =>
        new(await db.Products.Where(p => query.ProductIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, p => p.StockQuantity, ct));
}
