using Kofi.Ordering.Application.Services;
using Kofi.Ordering.Domain.Orders;
using Wolverine.Persistence;

namespace Kofi.Ordering.Application.Features.Orders.SendOrderConfirmation;

// Sent after a new order is committed, and again whenever the administrator asks.
public static class SendOrderConfirmationHandler
{
    public static Task Handle(SendOrderConfirmationCommand command, [Entity] Order order, IOrderEmailService email) =>
        email.SendOrderConfirmation(order);
}
