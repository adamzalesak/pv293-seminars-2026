namespace Kofi.Warehouse.Application.Features.Products.GetStockOuts;

public record StockOutPeriod
{
    public required DateTimeOffset From { get; init; }
    public required DateTimeOffset To { get; init; }
    public required TimeSpan Duration { get; init; }
}
