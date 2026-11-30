using Kofi.Catalog.Contracts.Events;
using Kofi.Warehouse.Application.Persistence;
using Kofi.Warehouse.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Warehouse.Application.EventHandlers;

// A new product starts with an empty shelf; the goods come with a restock.
public static class CreateStockItemOnProductCreatedHandler
{
    public static async Task Handle(ProductCreatedIntegrationEvent created, WarehouseDbContext db, CancellationToken ct)
    {
        // The same event may arrive again.
        if (await db.Products.AnyAsync(p => p.Id == created.ProductId, ct))
        {
            return;
        }

        db.Products.Add(Product.Create(created.ProductId, 0, Product.DefaultShelfLocation));
    }
}
