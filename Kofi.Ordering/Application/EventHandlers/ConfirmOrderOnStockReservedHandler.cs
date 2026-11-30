using Kofi.Ordering.Application.Features.Orders.SendOrderConfirmation;
using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Domain.Orders;
using Kofi.Warehouse.Contracts.Events;

namespace Kofi.Ordering.Application.EventHandlers;

public static class ConfirmOrderOnStockReservedHandler
{
    public static async Task<SendOrderConfirmationCommand?> Handle(StockReservedIntegrationEvent reserved, OrderingDbContext db,
        CancellationToken ct)
    {
        var order = await db.Orders.FindAsync([reserved.ReservationId], ct);

        // A delivery's reservation is its saga's; a confirmed order heard it already.
        if (order is not { Status: OrderStatus.Pending })
        {
            return null;
        }

        order.Confirm();
        return new SendOrderConfirmationCommand { Id = order.Id };
    }
}
