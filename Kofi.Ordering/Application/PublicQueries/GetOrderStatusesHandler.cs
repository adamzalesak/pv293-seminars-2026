using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.PublicQueries;

public static class GetOrderStatusesHandler
{
    public static async Task<OrderStatuses> Handle(GetOrderStatuses query, OrderingDbContext db, CancellationToken ct) =>
        new(await db.Orders.Where(o => query.OrderIds.Contains(o.Id)).ToDictionaryAsync(o => o.Id, o => o.Status.ToString(), ct));
}
