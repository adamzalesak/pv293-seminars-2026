using Kofi.Common.Abstractions;
using Kofi.Common.Services;
using Kofi.Ordering.Contracts.Queries;
using Kofi.Subscriptions.Application.Persistence;
using Kofi.Subscriptions.Domain.Subscriptions;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Kofi.Subscriptions.Application.EventHandlers;

public static class SendEmailOnDeliverySkippedHandler
{
    public static async Task Handle(DeliverySkipped skipped, SubscriptionsDbContext db, IMessageBus bus,
        IEmailTransport email, CancellationToken ct)
    {
        var customerId = await db.Subscriptions.Where(s => s.Id == skipped.SubscriptionId).Select(s => s.CustomerId).SingleAsync(ct);
        var customer = await bus.InvokeAsync<CustomerInfo?>(new GetCustomerInfo(customerId), ct) ?? throw new NotFoundException("Customer not found");
        await email.Send(customer.Email, "Your coffee delivery is skipped",
            $"We could not prepare your delivery: {skipped.Reason}. The next one comes as planned.");
    }
}
