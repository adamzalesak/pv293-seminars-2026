namespace Kofi.Warehouse.Domain.Products;

// Goods came in from a roaster, at the price we paid for each unit.
public record StockReceived(int Quantity, decimal UnitCost);
