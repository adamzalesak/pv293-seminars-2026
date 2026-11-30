using Kofi.Common.Services;
using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Application.Services;
using Kofi.Ordering.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.Features.Orders.GetOrders;

public static class GetOrdersHandler
{
    public static async Task<List<OrderSummary>> Handle(GetOrdersQuery query, OrderingDbContext db, ICurrentUser user,
        CancellationToken ct)
    {
        var q = db.Orders.AsQueryable();

        // A customer sees their own orders, the administrator everyone's.
        if (user.CustomerId != null)
        {
            q = q.Where(o => o.CustomerId == user.CustomerId);
        }

        if (query.OnlyPaid == true)
        {
            q = q.Where(o => o.Status == OrderStatus.Paid || o.Status == OrderStatus.Shipped);
        }

        if (query.From != null)
        {
            q = q.Where(o => o.CreatedAt >= query.From.Value);
        }

        q = query.SortBy switch
        {
            "total" => q.OrderByDescending(o => o.Items.Sum(i => i.UnitPrice.Amount * i.Quantity.Value)),
            "customer" => q.OrderBy(o => o.CustomerName),
            _ => q.OrderByDescending(o => o.CreatedAt),
        };

        // The total is summed in the database, so a listing does not drag
        // every order item across the wire to add it up.
        var rows = await q
            .Select(o => new
            {
                o.Id,
                o.CustomerName,
                o.Status,
                o.CreatedAt,
                ItemsTotal = o.Items.Sum(i => i.UnitPrice.Amount * i.Quantity.Value),
                DiscountPercent = o.Coupon != null ? o.Coupon.DiscountPercent : (int?)null,
            })
            .ToListAsync(ct);

        var result = new List<OrderSummary>();

        foreach (var row in rows)
        {
            result.Add(new OrderSummary
            {
                Id = row.Id,
                CustomerName = row.CustomerName,
                Status = row.Status.ToString(),
                CreatedAt = row.CreatedAt,
                Total = Pricing.CalculateTotal(row.ItemsTotal, row.DiscountPercent),
            });
        }

        return result;
    }
}
