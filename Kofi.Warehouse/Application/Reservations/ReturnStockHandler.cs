using Kofi.Warehouse.Application.Persistence;
using Kofi.Warehouse.Contracts.Commands;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Warehouse.Application.Reservations;

public static class ReturnStockHandler
{
    public static async Task Handle(ReturnStock command, WarehouseDbContext db, CancellationToken ct)
    {
        foreach (var line in command.Lines)
        {
            var product = await db.Products.SingleAsync(p => p.Id == line.ProductId, ct);
            product.Release(new Quantity(line.Quantity));
        }
    }
}
