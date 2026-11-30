using Kofi.Common.Abstractions;
using Kofi.Common.Services;
using Kofi.Ordering.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.Features.Customers.GetPaymentCard;

public static class GetPaymentCardHandler
{
    public static async Task<PaymentCard> Handle(GetPaymentCardQuery query, OrderingDbContext db, ICurrentUser user,
        CancellationToken ct)
    {
        return await db.Customers
                   .Where(c => c.Id == user.CustomerId)
                   .Select(c => new PaymentCard { Label = c.PaymentMethodToken == null ? null : c.PaymentCardLabel })
                   .FirstOrDefaultAsync(ct)
               ?? throw new NotFoundException("Customer not found");
    }
}
