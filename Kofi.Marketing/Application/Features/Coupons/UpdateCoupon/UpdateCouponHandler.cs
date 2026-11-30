using Kofi.Marketing.Domain.Coupons;
using Wolverine.Persistence;

namespace Kofi.Marketing.Application.Features.Coupons.UpdateCoupon;

public static class UpdateCouponHandler
{
    public static void Handle(UpdateCouponCommand command, [Entity] Coupon coupon) =>
        coupon.Update(new Discount(command.DiscountPercent), command.ExpiresAt, DateTime.Now);
}
