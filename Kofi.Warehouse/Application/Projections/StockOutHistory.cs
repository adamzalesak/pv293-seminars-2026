using JasperFx.Events;
using Kofi.Warehouse.Domain.Products;

namespace Kofi.Warehouse.Application.Projections;

// When and for how long the product was sold out. The time of every movement
// is enough to answer it; rebuilt from the events, it covers the whole stream,
// back to its first event.
public record StockOutHistory(Guid Id, int Quantity, DateTimeOffset? SoldOutSince, IReadOnlyList<StockOut> StockOuts)
{
    public static StockOutHistory Create(StockCounted counted) => new(counted.ProductId, counted.Quantity, null, []);

    public StockOutHistory Apply(IEvent<StockReserved> reserved) => Moved(-reserved.Data.Quantity, reserved.Timestamp);
    public StockOutHistory Apply(IEvent<StockReleased> released) => Moved(released.Data.Quantity, released.Timestamp);
    public StockOutHistory Apply(IEvent<StockReceived> received) => Moved(received.Data.Quantity, received.Timestamp);

    private StockOutHistory Moved(int by, DateTimeOffset at)
    {
        var quantity = Quantity + by;

        if (Quantity > 0 && quantity == 0)
        {
            return this with { Quantity = 0, SoldOutSince = at };
        }

        if (SoldOutSince is { } since && quantity > 0)
        {
            return this with { Quantity = quantity, SoldOutSince = null, StockOuts = [.. StockOuts, new StockOut(since, at)] };
        }

        return this with { Quantity = quantity };
    }
}
