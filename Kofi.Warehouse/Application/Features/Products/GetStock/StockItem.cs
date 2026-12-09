namespace Kofi.Warehouse.Application.Features.Products.GetStock;

public record StockItem
{
    public required Guid ProductId { get; init; }
    public required int StockQuantity { get; init; }
    public required string ShelfLocation { get; init; }
}
