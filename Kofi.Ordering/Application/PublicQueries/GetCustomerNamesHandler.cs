using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.PublicQueries;

public static class GetCustomerNamesHandler
{
    public static async Task<CustomerNames> Handle(GetCustomerNames query, OrderingDbContext db, CancellationToken ct) =>
        new(await db.Customers.Where(c => query.CustomerIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, c => c.Name, ct));
}
