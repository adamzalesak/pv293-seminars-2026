using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine.Persistence;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.ResumeSubscription;

public static class ResumeSubscriptionHandler
{
    public static void Handle(ResumeSubscriptionCommand command, [Entity] Subscription subscription) =>
        subscription.Resume(command.NextDeliveryOn.ToDateTime(TimeOnly.MinValue), DateTime.Now);
}
