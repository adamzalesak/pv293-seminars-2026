using Kofi.Common.Demo;
using Kofi.Marketing.Application.Persistence;
using Kofi.Marketing.Domain.Coupons;
using Kofi.Subscriptions.Contracts.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Kofi.Marketing.Application.EventHandlers;

public static class IssueReferralCouponOnSubscriptionActivatedHandler
{
    public static async Task Handle(SubscriptionActivatedIntegrationEvent activated, MarketingDbContext db,
        IOptions<DemoOptions> demo, CancellationToken ct)
    {
        await Task.Delay(demo.Value.MarketingDelayMs, ct);

        // The same event may arrive again: one referral code per subscription.
        if (await db.Coupons.AnyAsync(c => c.SubscriptionId == activated.SubscriptionId, ct))
        {
            return;
        }

        db.Coupons.Add(Coupon.IssueReferral(ReferralCode.Generate(), activated.CustomerId, activated.SubscriptionId,
            activated.ActivatedAt));
    }
}
