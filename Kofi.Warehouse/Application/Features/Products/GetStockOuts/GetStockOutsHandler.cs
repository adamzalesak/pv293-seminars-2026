using Kofi.Common.Abstractions;
using Kofi.Warehouse.Application.Projections;
using Marten;

namespace Kofi.Warehouse.Application.Features.Products.GetStockOuts;

public static class GetStockOutsHandler
{
    public static async Task<StockOutsResponse> Handle(GetStockOutsQuery query, IQuerySession session, CancellationToken ct)
    {
        var history = await session.LoadAsync<StockOutHistory>(query.Id, ct)
                      ?? throw new NotFoundException("Product stock not found");

        var periods = history.StockOuts
            // Marten keeps the time of an event in UTC; the shop answers in local time.
            .Select(o => new StockOutPeriod { From = o.From.ToLocalTime(), To = o.To.ToLocalTime(), Duration = o.To - o.From })
            .ToList();

        return new StockOutsResponse
        {
            ProductId = history.Id,
            SoldOutSince = history.SoldOutSince?.ToLocalTime(),
            Periods = periods,
            Total = periods.Aggregate(TimeSpan.Zero, (total, p) => total + p.Duration),
        };
    }
}
