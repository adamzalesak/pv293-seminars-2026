namespace Kofi.Warehouse.Domain.Products;

// The stock of one product, folded from its stream of movements. A decision
// returns the event that records it; only Apply moves the state on, and every
// Apply returns a new state instead of changing this one.
public record Product(Guid Id, int StockQuantity, string ShelfLocation)
{
    public const string DefaultShelfLocation = "A-01";

    public static Product Create(StockCounted counted) =>
        new(counted.ProductId, counted.Quantity, counted.ShelfLocation);

    public StockReceived Restock(Quantity quantity, decimal unitCost) =>
        unitCost < 0 ? throw new DomainRuleException("A purchase price cannot be negative.") : new(quantity.Value, unitCost);

    // The goods are put aside for an order or a delivery; for us that is also
    // when they leave the stock.
    public StockReserved Reserve(Guid reservationId, Quantity quantity) =>
        quantity.Value > StockQuantity
            ? throw new DomainRuleException("Not enough stock.")
            : new(reservationId, quantity.Value);

    public StockReleased Release(Guid reservationId, Quantity quantity) => new(reservationId, quantity.Value);

    public ShelfLocationChanged MoveTo(string shelfLocation) => new(shelfLocation);

    public Product Apply(StockReceived received) => this with { StockQuantity = StockQuantity + received.Quantity };
    public Product Apply(StockReserved reserved) => this with { StockQuantity = StockQuantity - reserved.Quantity };
    public Product Apply(StockReleased released) => this with { StockQuantity = StockQuantity + released.Quantity };
    public Product Apply(ShelfLocationChanged moved) => this with { ShelfLocation = moved.ShelfLocation };
}
