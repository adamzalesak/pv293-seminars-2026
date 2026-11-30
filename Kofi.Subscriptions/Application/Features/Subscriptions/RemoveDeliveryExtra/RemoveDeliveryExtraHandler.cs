using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine.Persistence;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.RemoveDeliveryExtra;

public static class RemoveDeliveryExtraHandler
{
    public static void Handle(RemoveDeliveryExtraCommand command, [Entity] Subscription subscription) =>
        subscription.RemoveExtra(command.DeliveryId, command.ProductId);
}
