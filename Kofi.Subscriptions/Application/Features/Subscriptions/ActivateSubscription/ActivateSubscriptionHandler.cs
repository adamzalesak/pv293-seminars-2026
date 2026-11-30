using Kofi.Common.Abstractions;
using Kofi.Ordering.Contracts.Queries;
using Kofi.Subscriptions.Application.Services;
using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine.Persistence;
using Wolverine;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.ActivateSubscription;

public static class ActivateSubscriptionHandler
{
    public static async Task<ActivateSubscriptionResponse> Handle(ActivateSubscriptionCommand command,
        [Entity] Subscription subscription, IMessageBus bus, IDeliveryProducts products, CancellationToken ct)
    {
        // The card is the customer's, saved in Ordering; it is charged for every delivery.
        var customer = await bus.InvokeAsync<CustomerInfo?>(new GetCustomerInfo(subscription.CustomerId), ct)
            ?? throw new NotFoundException("Customer not found");
        if (!customer.HasSavedCard)
        {
            throw new DomainRuleException("There is no saved card; authorise one first");
        }

        var now = DateTime.Now;
        subscription.Activate(now);

        if (subscription.Deliveries.FirstOrDefault(d => d.Status == DeliveryStatus.Scheduled && d.ScheduledFor <= now) is { } due)
        {
            await products.EnsureOnSale(due, ct);
            subscription.StartDelivery(due.Id, now);
        }

        return new ActivateSubscriptionResponse { Status = subscription.Status.ToString() };
    }
}
