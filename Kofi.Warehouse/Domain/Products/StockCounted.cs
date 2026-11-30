namespace Kofi.Warehouse.Domain.Products;

// The first event of every stream: what was on the shelf when the stream
// began, and what it cost us. At the switch to event sourcing these are the
// numbers of the accountant's last count.
public record StockCounted(Guid ProductId, int Quantity, decimal UnitCost, string ShelfLocation);
