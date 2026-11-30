using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Contracts.Events;
using Kofi.Ordering.Domain.Orders;

namespace Kofi.Ordering.Application.EventHandlers;

// The domain event says only that the order was paid; who paid, with which
// coupon and for which delivery is added here, for the other modules.
public static class PublishOrderPaidHandler
{
    public static async Task<OrderPaidIntegrationEvent> Handle(OrderPaid paid, OrderingDbContext db, CancellationToken ct)
    {
        var order = await db.Orders.FindAsync([paid.OrderId], ct) ?? throw new InvalidOperationException("A paid order is missing");
        return new OrderPaidIntegrationEvent(order.Id, order.CustomerId, order.Coupon?.Code, order.DeliveryId);
    }
}
