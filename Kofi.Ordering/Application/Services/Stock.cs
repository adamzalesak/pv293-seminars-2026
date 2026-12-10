using Kofi.Common.Domain;
using Kofi.Ordering.Domain.Orders;
using Kofi.Warehouse.Contracts.Commands;
using Wolverine;

namespace Kofi.Ordering.Application.Services;

public static class Stock
{
    public static List<StockLine> Lines(IEnumerable<OrderItem> items) =>
        items.Select(i => new StockLine(i.ProductId, i.Quantity.Value)).ToList();

    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(1);

    // Warehouse answers right away, in a transaction of its own. When it is out
    // of reach, the caller gets a TimeoutException after a second, and the
    // request expires, so the warehouse does not reserve for nobody later.
    public static async Task Reserve(IMessageBus bus, Guid reservationId, IEnumerable<OrderItem> items, CancellationToken ct)
    {
        var result = await bus.InvokeAsync<StockReservationResult>(new ReserveStock(reservationId, Lines(items)),
            new DeliveryOptions { DeliverWithin = Wait }, ct, Wait);

        if (!result.Reserved)
        {
            throw new DomainRuleException("Not enough stock.");
        }
    }

    public static ReturnStock Return(Guid orderId, IEnumerable<OrderItem> items) => new(orderId, Lines(items));
}
