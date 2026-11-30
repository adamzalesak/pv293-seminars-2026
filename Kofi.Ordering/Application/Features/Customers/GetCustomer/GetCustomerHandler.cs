using Kofi.Ordering.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.Features.Customers.GetCustomer;

public static class GetCustomerHandler
{
    public static async Task<CustomerDetail?> Handle(GetCustomerQuery query, OrderingDbContext db, CancellationToken ct)
    {
        return await db.Customers
            .Where(c => c.Id == query.Id)
            .Select(c => new CustomerDetail
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email.Value,
                Street = c.ShippingAddress.Street,
                City = c.ShippingAddress.City,
                Zip = c.ShippingAddress.Zip,
                RegisteredAt = c.RegisteredAt,
                IsVip = c.IsVip
            })
            .FirstOrDefaultAsync(ct);
    }
}
