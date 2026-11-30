using Kofi.Catalog.Contracts.Queries;
using Kofi.Common.Abstractions;
using Kofi.Ordering.Application.Services;
using Kofi.Ordering.Domain.Orders;
using Wolverine.Persistence;
using Wolverine;

namespace Kofi.Ordering.Application.Features.Orders.AddItemToOrder;

public static class AddItemToOrderHandler
{
    public static async Task Handle(AddItemToOrderCommand command, [Entity] Order order, IMessageBus bus,
        CancellationToken ct)
    {
        var product = await bus.InvokeAsync<ProductInfo?>(new GetProductInfo(command.ProductId), ct)
            ?? throw new NotFoundException("Product not found");
        if (!product.CanBeSold)
        {
            throw new DomainRuleException("Product is no longer available");
        }

        var item = OrderItem.Create(product.Id, product.Name, new Quantity(command.Quantity), new Price(product.Price, product.Currency));
        order.AddItem(item);

        // Each added item is a reservation of its own.
        await Stock.Reserve(bus, Guid.NewGuid(), [item], ct);
    }
}
