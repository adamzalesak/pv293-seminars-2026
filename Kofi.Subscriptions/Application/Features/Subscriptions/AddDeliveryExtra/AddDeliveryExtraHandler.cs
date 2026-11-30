using Kofi.Catalog.Contracts.Queries;
using Kofi.Common.Abstractions;
using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine.Persistence;
using Wolverine;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.AddDeliveryExtra;

public static class AddDeliveryExtraHandler
{
    public static async Task Handle(AddDeliveryExtraCommand command, [Entity] Subscription subscription, IMessageBus bus,
        CancellationToken ct)
    {
        var product = await bus.InvokeAsync<ProductInfo?>(new GetProductInfo(command.ProductId), ct)
            ?? throw new NotFoundException("Product not found");
        subscription.AddExtra(command.DeliveryId,
            new OfferedProduct(product.Id, product.Name, new Price(product.Price, product.Currency), product.CanBeSubscribed),
            new Quantity(command.Quantity));
    }
}
