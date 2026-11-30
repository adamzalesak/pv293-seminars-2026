using Kofi.Warehouse.Domain.Products;

namespace Kofi.Warehouse.Application.Projections;

// The stock valued at the weighted average purchase price. A receipt moves
// the average; goods that leave or come back are valued at it. Folded from the
// stream whenever someone asks, up to the moment they ask about.
public record StockValuation(Guid Id, int Quantity, decimal AverageUnitCost)
{
    public decimal Value => Math.Round(Quantity * AverageUnitCost, 2);

    public static StockValuation Create(StockCounted counted) => new(counted.ProductId, counted.Quantity, counted.UnitCost);

    public StockValuation Apply(StockReceived received)
    {
        var quantity = Quantity + received.Quantity;
        return this with
        {
            Quantity = quantity,
            AverageUnitCost = (Quantity * AverageUnitCost + received.Quantity * received.UnitCost) / quantity,
        };
    }

    public StockValuation Apply(StockReserved reserved) => this with { Quantity = Quantity - reserved.Quantity };
    public StockValuation Apply(StockReleased released) => this with { Quantity = Quantity + released.Quantity };
}
