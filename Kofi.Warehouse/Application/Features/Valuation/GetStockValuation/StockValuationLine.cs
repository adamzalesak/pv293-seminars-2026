namespace Kofi.Warehouse.Application.Features.Valuation.GetStockValuation;

public record StockValuationLine
{
    public required Guid ProductId { get; init; }
    public required int Quantity { get; init; }
    public required decimal AverageUnitCost { get; init; }
    public required decimal Value { get; init; }
}
