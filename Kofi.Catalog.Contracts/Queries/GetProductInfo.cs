namespace Kofi.Catalog.Contracts.Queries;

// Answered with a ProductInfo, or null for a product the catalogue does not know.
public record GetProductInfo(Guid ProductId);
