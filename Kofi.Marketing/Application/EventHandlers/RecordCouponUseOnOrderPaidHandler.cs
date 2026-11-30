using Kofi.Marketing.Application.Persistence;
using Kofi.Marketing.Domain.Coupons;
using Kofi.Ordering.Contracts.Events;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Marketing.Application.EventHandlers;

public static class RecordCouponUseOnOrderPaidHandler
{
    public static async Task Handle(OrderPaidIntegrationEvent paid, MarketingDbContext db, CancellationToken ct)
    {
        if (paid.CouponCode is null)
        {
            return;
        }

        var code = new CouponCode(paid.CouponCode);
        // The order was paid with this code: record it, never refuse the fact.
        var coupon = await db.Coupons.FirstOrDefaultAsync(c => c.Code.Value == code.Value, ct);
        coupon?.RecordUse(paid.CustomerId, paid.OrderId, DateTime.Now);
    }
}
