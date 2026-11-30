namespace Kofi.Warehouse.Application.Features.Valuation.GetStockValuation;

public record StockValuationResponse
{
    public required DateTime At { get; init; }
    public required List<StockValuationLine> Lines { get; init; }
    public required decimal TotalValue { get; init; }
}
