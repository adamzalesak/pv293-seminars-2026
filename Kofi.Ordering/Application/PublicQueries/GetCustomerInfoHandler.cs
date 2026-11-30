using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.PublicQueries;

public static class GetCustomerInfoHandler
{
    public static Task<CustomerInfo?> Handle(GetCustomerInfo query, OrderingDbContext db, CancellationToken ct) => db.Customers
        .Where(c => c.Id == query.CustomerId)
        .Select(c => new CustomerInfo(c.Id, c.Name, c.Email.Value, c.PaymentMethodToken != null, c.PaymentCardLabel))
        .FirstOrDefaultAsync(ct);
}
