namespace Kofi.Warehouse.Contracts.Queries;

// Answered with AvailableStock: what is on the shelf now, per product.
public record GetAvailableStock(IReadOnlyList<Guid> ProductIds);
