using Kofi.Ordering.Application.Services;
using Kofi.Ordering.Domain.Orders;
using Kofi.Warehouse.Contracts.Commands;
using Wolverine.Persistence;

namespace Kofi.Ordering.Application.Features.Orders.RemoveItemFromOrder;

public static class RemoveItemFromOrderHandler
{
    // The goods go back to Warehouse after this transaction commits.
    public static ReturnStock Handle(RemoveItemFromOrderCommand command, [Entity] Order order) =>
        Stock.Return(order.Id, [order.RemoveItem(command.OrderItemId)]);
}
