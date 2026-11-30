using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine.Persistence;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.PauseSubscription;

public static class PauseSubscriptionHandler
{
    public static void Handle(PauseSubscriptionCommand command, [Entity] Subscription subscription) =>
        subscription.Pause(DateTime.Now);
}
