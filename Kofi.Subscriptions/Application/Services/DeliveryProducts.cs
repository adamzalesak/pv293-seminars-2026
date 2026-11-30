using Kofi.Catalog.Contracts.Queries;
using Kofi.Common.Abstractions;
using Kofi.Subscriptions.Domain.Subscriptions;
using Wolverine;

namespace Kofi.Subscriptions.Application.Services;

public class DeliveryProducts(IMessageBus bus) : IDeliveryProducts
{
    public async Task EnsureOnSale(Delivery delivery, CancellationToken ct)
    {
        foreach (var id in delivery.Extras.Select(e => e.ProductId).Prepend(delivery.ProductId).Distinct())
        {
            var product = await bus.InvokeAsync<ProductInfo?>(new GetProductInfo(id), ct) ?? throw new NotFoundException("Product not found");
            if (!product.CanBeSold)
            {
                throw new DomainRuleException("A delivery product is no longer available");
            }
        }
    }
}
