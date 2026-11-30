using Kofi.Common.Abstractions;
using Kofi.Common.Services;
using Kofi.Ordering.Contracts.Queries;
using Kofi.Subscriptions.Application.Persistence;
using Kofi.Subscriptions.Domain.Subscriptions;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Kofi.Subscriptions.Application.EventHandlers;

public static class SendWelcomeEmailOnSubscriptionActivatedHandler
{
    public static async Task Handle(SubscriptionActivated activated, SubscriptionsDbContext db, IMessageBus bus,
        IEmailTransport email, CancellationToken ct)
    {
        var sub = await db.Subscriptions.Where(s => s.Id == activated.SubscriptionId)
            .Select(s => new { s.Id, s.CustomerId, s.Plan.ProductName, Quantity = s.Plan.Quantity.Value, s.Plan.IntervalDays })
            .SingleAsync(ct);

        var customer = await bus.InvokeAsync<CustomerInfo?>(new GetCustomerInfo(sub.CustomerId), ct)
            ?? throw new NotFoundException("Customer not found");
        await email.Send(customer.Email, "Your subscription is active",
            $"Subscription {sub.Id} is active: {sub.Quantity} x {sub.ProductName} every {sub.IntervalDays} days.");
    }
}
