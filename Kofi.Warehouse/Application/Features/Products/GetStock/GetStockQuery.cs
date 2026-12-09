namespace Kofi.Warehouse.Application.Features.Products.GetStock;

// The stock of every product, or of one when an id is given.
public record GetStockQuery
{
    public Guid? Id { get; init; }
}
