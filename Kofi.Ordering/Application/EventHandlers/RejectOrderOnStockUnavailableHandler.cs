using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Domain.Orders;
using Kofi.Warehouse.Contracts.Events;

namespace Kofi.Ordering.Application.EventHandlers;

public static class RejectOrderOnStockUnavailableHandler
{
    public static async Task Handle(StockUnavailableIntegrationEvent unavailable, OrderingDbContext db, CancellationToken ct)
    {
        var order = await db.Orders.FindAsync([unavailable.ReservationId], ct);

        // A delivery's answer is its saga's; a rejected order heard it already.
        if (order is { Status: OrderStatus.Pending })
        {
            order.Reject();
        }
    }
}
