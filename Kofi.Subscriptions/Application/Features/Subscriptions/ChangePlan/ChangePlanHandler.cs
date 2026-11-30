using Kofi.Catalog.Contracts.Queries;
using Kofi.Common.Abstractions;
using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine.Persistence;
using Wolverine;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.ChangePlan;

public static class ChangePlanHandler
{
    public static async Task Handle(ChangePlanCommand command, [Entity] Subscription subscription, IMessageBus bus,
        CancellationToken ct)
    {
        var product = await bus.InvokeAsync<ProductInfo?>(new GetProductInfo(command.ProductId), ct)
                      ?? throw new NotFoundException("Product not found");

        var offer = new OfferedProduct(product.Id, product.Name, new Price(product.Price, product.Currency), product.CanBeSubscribed);

        subscription.ChangePlan(offer, new Quantity(command.Quantity), command.IntervalDays);
    }
}
