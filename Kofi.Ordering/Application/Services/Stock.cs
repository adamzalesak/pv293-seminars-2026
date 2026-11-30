using Kofi.Common.Domain;
using Kofi.Ordering.Domain.Orders;
using Kofi.Warehouse.Contracts.Commands;
using Kofi.Warehouse.Contracts.Events;
using Wolverine;

namespace Kofi.Ordering.Application.Services;

public static class Stock
{
    public static List<StockLine> Lines(IEnumerable<OrderItem> items) =>
        items.Select(i => new StockLine(i.ProductId, i.Quantity.Value)).ToList();

    // Warehouse answers right away, in a transaction of its own.
    public static async Task Reserve(IMessageBus bus, Guid reservationId, IEnumerable<OrderItem> items, CancellationToken ct)
    {
        var answer = await bus.InvokeAsync<object>(new ReserveStock(reservationId, Lines(items)), ct);

        if (answer is StockUnavailableIntegrationEvent)
        {
            throw new DomainRuleException("Not enough stock.");
        }
    }

    public static ReturnStock Return(Guid orderId, IEnumerable<OrderItem> items) => new(orderId, Lines(items));
}
