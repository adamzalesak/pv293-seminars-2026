using Kofi.Ordering.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.Features.Customers.GetCustomers;

public static class GetCustomersHandler
{
    public static async Task<List<CustomerSummary>> Handle(GetCustomersQuery query, OrderingDbContext db, CancellationToken ct)
    {
        return await db.Customers
            .Select(c => new CustomerSummary { Id = c.Id, Name = c.Name, Email = c.Email.Value, IsVip = c.IsVip })
            .ToListAsync(ct);
    }
}
