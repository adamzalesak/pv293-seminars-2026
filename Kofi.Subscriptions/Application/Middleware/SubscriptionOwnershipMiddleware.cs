using Kofi.Common.Abstractions;
using Kofi.Common.Services;
using Kofi.Subscriptions.Domain.Subscriptions;

namespace Kofi.Subscriptions.Application.Middleware;

// A customer may only see and change their own subscription. Someone else's
// looks exactly like one that does not exist. The administrator, and messages
// sent by the system itself, see them all. Runs before every handler that
// takes a Subscription, once it is loaded.
public static class SubscriptionOwnershipMiddleware
{
    public static void Before(Subscription subscription, ICurrentUser user)
    {
        if (user.CustomerId != null && subscription.CustomerId != user.CustomerId)
        {
            throw new NotFoundException("Subscription not found");
        }
    }
}
