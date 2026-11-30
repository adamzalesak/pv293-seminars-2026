using Kofi.Subscriptions.Application.Services;
using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine.Persistence;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.PrepareDelivery;

// The delivery is announced as due; whoever fulfils it reports back by event.
public static class PrepareDeliveryHandler
{
    public static async Task Handle(PrepareDeliveryCommand command, [Entity] Subscription subscription,
        IDeliveryProducts products, CancellationToken ct)
    {
        if (subscription.Deliveries.SingleOrDefault(d => d.Id == command.DeliveryId) is { } delivery)
        {
            await products.EnsureOnSale(delivery, ct);
        }

        subscription.StartDelivery(command.DeliveryId, DateTime.Now);
    }
}
