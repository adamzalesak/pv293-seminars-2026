using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Application.Services;
using Kofi.Ordering.Domain.Orders;
using Kofi.Warehouse.Contracts.Commands;

namespace Kofi.Ordering.Application.EventHandlers;

// The order is saved; now Warehouse is asked for its goods. The order's id is
// the reservation's id.
public static class ReserveStockOnOrderPlacedHandler
{
    public static async Task<ReserveStock> Handle(OrderPlaced placed, OrderingDbContext db, CancellationToken ct)
    {
        var order = await db.Orders.FindAsync([placed.OrderId], ct) ?? throw new InvalidOperationException("A placed order is missing");
        return new ReserveStock(order.Id, Stock.Lines(order.Items));
    }
}
