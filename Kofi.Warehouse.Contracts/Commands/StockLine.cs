namespace Kofi.Warehouse.Contracts.Commands;

public record StockLine(Guid ProductId, int Quantity);
