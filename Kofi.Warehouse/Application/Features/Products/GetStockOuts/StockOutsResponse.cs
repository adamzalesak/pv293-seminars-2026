namespace Kofi.Warehouse.Application.Features.Products.GetStockOuts;

public record StockOutsResponse
{
    public required Guid ProductId { get; init; }

    // Set while the product is sold out right now.
    public required DateTimeOffset? SoldOutSince { get; init; }
    public required List<StockOutPeriod> Periods { get; init; }
    public required TimeSpan Total { get; init; }
}
