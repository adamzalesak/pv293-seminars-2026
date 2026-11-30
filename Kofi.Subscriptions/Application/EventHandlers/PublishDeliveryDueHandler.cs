using Kofi.Subscriptions.Contracts.Events;
using Kofi.Subscriptions.Domain.Subscriptions;

namespace Kofi.Subscriptions.Application.EventHandlers;

// The returned event leaves with the handler's transaction.
public static class PublishDeliveryDueHandler
{
    public static DeliveryDueIntegrationEvent Handle(DeliveryDue due) =>
        new(due.DeliveryId, due.SubscriptionId, due.CustomerId,
            due.Lines.Select(l => new DeliveryDueLine(l.ProductId, l.ProductName, l.Quantity.Value, l.UnitPrice.Amount,
                l.UnitPrice.Currency)).ToList(), due.DueAt);
}
