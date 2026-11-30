using Kofi.Common.Abstractions;
using Kofi.Marketing.Application.Persistence;
using Kofi.Marketing.Contracts.Queries;
using Kofi.Marketing.Domain.Coupons;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Marketing.Application.PublicQueries;

public static class ValidateCouponHandler
{
    public static async Task<CouponDiscount> Handle(ValidateCoupon query, MarketingDbContext db, CancellationToken ct)
    {
        var wanted = new CouponCode(query.Code);
        var coupon = await db.Coupons.FirstOrDefaultAsync(c => c.Code.Value == wanted.Value, ct) ??
                     throw new NotFoundException("Coupon not found");

        coupon.EnsureUsableBy(query.CustomerId, DateTime.Now);
        return new CouponDiscount(coupon.Code.Value, coupon.Discount.Percent);
    }
}
