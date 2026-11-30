using Kofi.Common.Services;
using Kofi.Ordering.Application.Services;
using Kofi.Ordering.Domain.Orders;
using Kofi.Warehouse.Contracts.Commands;
using Wolverine.Persistence;

namespace Kofi.Ordering.Application.Features.Orders.CancelOrder;

public static class CancelOrderHandler
{
    // The goods go back to Warehouse after this transaction commits.
    public static async Task<ReturnStock> Handle(CancelOrderCommand command, [Entity] Order order, IOrderEmailService email,
        IPaymentGatewayClient payments)
    {
        order.Cancel();

        if (order.PaymentId is { } paymentId)
        {
            await payments.CancelOrRefund(paymentId);
        }

        await email.SendOrderCancelled(order);

        return Stock.Return(order.Id, order.Items);
    }
}
