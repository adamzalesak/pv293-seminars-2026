using Kofi.Marketing.Domain.Coupons;
using Wolverine.Persistence;

namespace Kofi.Marketing.Application.Features.Coupons.InvalidateCoupon;

public static class InvalidateCouponHandler
{
    public static void Handle(InvalidateCouponCommand command, [Entity] Coupon coupon) => coupon.Invalidate();
}
