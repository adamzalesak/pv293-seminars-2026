using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine.Persistence;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.SkipDelivery;

public static class SkipDeliveryHandler
{
    public static void Handle(SkipDeliveryCommand command, [Entity] Subscription subscription) =>
        subscription.SkipNextDelivery(DateTime.Now);
}
