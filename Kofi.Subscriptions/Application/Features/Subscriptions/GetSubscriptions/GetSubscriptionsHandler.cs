using Kofi.Common.Services;
using Kofi.Ordering.Contracts.Queries;
using Kofi.Subscriptions.Application.Persistence;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.GetSubscriptions;

public static class GetSubscriptionsHandler
{
    public static async Task<List<SubscriptionSummary>> Handle(GetSubscriptionsQuery query, SubscriptionsDbContext db,
        IMessageBus bus, ICurrentUser user, CancellationToken ct)
    {
        var q = db.Subscriptions.AsQueryable();

        if (user.CustomerId is { } customerId)
        {
            q = q.Where(s => s.CustomerId == customerId);
        }

        var rows = await q.Select(s => new SubscriptionSummary
            {
                Id = s.Id,
                CustomerId = s.CustomerId,
                CustomerName = "",
                ProductName = s.Plan.ProductName,
                Status = s.Status.ToString(),
                NextDeliveryAt = s.NextDeliveryAt
            })
            .ToListAsync(ct);
        var names = (await bus.InvokeAsync<CustomerNames>(new GetCustomerNames(rows.Select(s => s.CustomerId).Distinct().ToList()), ct)).Names;

        return rows.Select(s => s with { CustomerName = names.GetValueOrDefault(s.CustomerId, "") }).ToList();
    }
}
