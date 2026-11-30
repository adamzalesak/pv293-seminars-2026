using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine.Persistence;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.CancelSubscription;

public static class CancelSubscriptionHandler
{
    public static void Handle(CancelSubscriptionCommand command, [Entity] Subscription subscription) =>
        subscription.Cancel(DateTime.Now);
}
