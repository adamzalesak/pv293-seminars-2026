using Kofi.Ordering.Contracts.Events;
using Kofi.Subscriptions.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Subscriptions.Application.EventHandlers;

public static class SkipDeliveryOnOrderFailureHandler
{
    public static Task Handle(OrderFailedIntegrationEvent failed, SubscriptionsDbContext db, CancellationToken ct) =>
        Skip(db, failed.DeliveryId, null, failed.Reason, ct);

    public static Task Handle(OrderCancelledIntegrationEvent cancelled, SubscriptionsDbContext db, CancellationToken ct) =>
        cancelled.DeliveryId is { } deliveryId
            ? Skip(db, deliveryId, cancelled.OrderId, cancelled.Reason, ct)
            : Task.CompletedTask;

    private static async Task Skip(SubscriptionsDbContext db, Guid deliveryId, Guid? orderId, string reason, CancellationToken ct)
    {
        var subscription = await db.Subscriptions.SingleAsync(s => s.Deliveries.Any(d => d.Id == deliveryId), ct);
        subscription.SkipFailedDelivery(deliveryId, orderId, reason);
    }
}
