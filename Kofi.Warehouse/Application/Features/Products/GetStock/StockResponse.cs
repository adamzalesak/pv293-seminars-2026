namespace Kofi.Warehouse.Application.Features.Products.GetStock;

public record StockResponse
{
    public required List<StockItem> Items { get; init; }
}
