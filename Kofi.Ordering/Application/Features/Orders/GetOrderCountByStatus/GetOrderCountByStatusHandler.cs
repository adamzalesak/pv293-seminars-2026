using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.Features.Orders.GetOrderCountByStatus;

public static class GetOrderCountByStatusHandler
{
    public static async Task<int> Handle(GetOrderCountByStatusQuery query, OrderingDbContext db, CancellationToken ct)
    {
        if (!Enum.TryParse<OrderStatus>(query.Status, true, out var status))
        {
            return 0;
        }

        return await db.Orders.CountAsync(o => o.Status == status, ct);
    }
}
