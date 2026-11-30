using Kofi.Warehouse.Application.Projections;
using Kofi.Warehouse.Domain.Products;
using Marten;

namespace Kofi.Warehouse.Application.Features.Valuation.GetStockValuation;

// What was in the warehouse, and what was it worth, at a given moment. Every product's stream is folded up to that moment; with
// a hundred products that is fast enough to do on every request.
public static class GetStockValuationHandler
{
    public static async Task<StockValuationResponse> Handle(GetStockValuationQuery query, IQuerySession session,
        CancellationToken ct)
    {
        var at = query.At ?? DateTime.Now;
        // Marten keeps the time of every event in UTC.
        var until = new DateTimeOffset(at).ToUniversalTime();
        var ids = await session.Query<Product>().Select(p => p.Id).ToListAsync(ct);

        var lines = new List<StockValuationLine>();
        foreach (var id in ids)
        {
            // Null for a product whose stream began after that moment.
            if (await session.Events.AggregateStreamAsync<StockValuation>(id, timestamp: until, token: ct) is { } valuation)
            {
                lines.Add(new StockValuationLine
                {
                    ProductId = id,
                    Quantity = valuation.Quantity,
                    AverageUnitCost = Math.Round(valuation.AverageUnitCost, 2),
                    Value = valuation.Value,
                });
            }
        }

        return new StockValuationResponse { At = at, Lines = lines, TotalValue = lines.Sum(l => l.Value) };
    }
}
