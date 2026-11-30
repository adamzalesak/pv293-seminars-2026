namespace Kofi.Warehouse.Application.Features.Valuation.GetStockValuation;

public record GetStockValuationQuery
{
    // Now, when not given.
    public DateTime? At { get; init; }
}
