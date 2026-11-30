using Kofi.Catalog.Contracts.Queries;
using Kofi.Common.Abstractions;
using Kofi.Common.Services;
using Kofi.Ordering.Contracts.Queries;
using Kofi.Subscriptions.Application.Persistence;
using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.Subscribe;

public static class SubscribeHandler
{
    public static async Task<SubscribeResponse> Handle(SubscribeCommand command, SubscriptionsDbContext db,
        IMessageBus bus, ICurrentUser user, CancellationToken ct)
    {
        // The customer subscribing is the one signed in.
        var customer = await bus.InvokeAsync<CustomerInfo?>(new GetCustomerInfo(user.CustomerId ?? Guid.Empty), ct)
                       ?? throw new DomainRuleException("Only a signed-in customer can subscribe");
        var product = await bus.InvokeAsync<ProductInfo?>(new GetProductInfo(command.ProductId), ct)
                      ?? throw new NotFoundException("Product not found");

        var offer = new OfferedProduct(product.Id, product.Name, new Price(product.Price, product.Currency), product.CanBeSubscribed);

        // Nothing is planned or charged until the subscription is activated.
        var subscription = Subscription.Create(customer.Id, offer, new Quantity(command.Quantity), command.IntervalDays,
            firstDeliveryOn: command.FirstDeliveryOn.ToDateTime(TimeOnly.MinValue), now: DateTime.Now);
        db.Subscriptions.Add(subscription);

        return new SubscribeResponse
        {
            Id = subscription.Id,
            Status = subscription.Status.ToString(),
        };
    }
}
