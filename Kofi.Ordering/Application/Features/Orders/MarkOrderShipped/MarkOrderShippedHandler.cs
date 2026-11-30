using Kofi.Ordering.Application.Services;
using Kofi.Ordering.Domain.Orders;
using Wolverine.Persistence;

namespace Kofi.Ordering.Application.Features.Orders.MarkOrderShipped;

public static class MarkOrderShippedHandler
{
    public static async Task Handle(MarkOrderShippedCommand command, [Entity] Order order, IOrderEmailService email)
    {
        order.Ship();
        await email.SendShippingNotification(order);
    }
}
