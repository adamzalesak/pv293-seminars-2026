namespace Kofi.Warehouse.Contracts.Commands;

// Goods of an order that will not be shipped after all go back on the shelf.
public record ReturnStock(Guid OrderId, IReadOnlyList<StockLine> Lines);
