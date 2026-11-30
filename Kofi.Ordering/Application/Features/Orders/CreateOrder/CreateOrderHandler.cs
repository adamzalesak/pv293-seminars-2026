using Kofi.Catalog.Contracts.Queries;
using Kofi.Common.Abstractions;
using Kofi.Common.Services;
using Kofi.Marketing.Contracts.Queries;
using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Application.Services;
using Kofi.Ordering.Domain.Orders;
using Wolverine;

namespace Kofi.Ordering.Application.Features.Orders.CreateOrder;

// The order is saved as Pending; Warehouse reserves its goods after the
// commit and the answer confirms or rejects it (ADR-0013).
public static class CreateOrderHandler
{
    public static async Task<CreateOrderResponse> Handle(CreateOrderCommand command, OrderingDbContext db,
        IMessageBus bus, ICurrentUser user, CancellationToken ct)
    {
        var customer = await db.Customers.FindAsync([user.CustomerId ?? Guid.Empty], ct) ?? throw new NotFoundException("Customer not found");

        AppliedCoupon? coupon = null;
        if (!string.IsNullOrWhiteSpace(command.CouponCode))
        {
            var discount = await bus.InvokeAsync<CouponDiscount>(new ValidateCoupon(command.CouponCode, customer.Id), ct);
            coupon = new AppliedCoupon(discount.Code, discount.DiscountPercent);
        }

        var lines = new List<OrderItem>();

        foreach (var requested in command.Items)
        {
            var product = await bus.InvokeAsync<ProductInfo?>(new GetProductInfo(requested.ProductId), ct)
                ?? throw new NotFoundException("Product not found");
            if (!product.CanBeSold)
            {
                throw new DomainRuleException("Product is no longer available");
            }

            lines.Add(OrderItem.Create(product.Id, product.Name, new Quantity(requested.Quantity),
                new Price(product.Price, product.Currency)));
        }

        var order = Order.Place(Guid.NewGuid(), customer.Id, command.CustomerName, customer.Email,
            new ShippingAddress(command.Street, command.City, command.Zip), DateTime.Now, lines, coupon);
        db.Orders.Add(order);

        var total = Pricing.CalculateTotal(Pricing.CalculateItemsTotal(order.Items), order.Coupon?.DiscountPercent);
        return new CreateOrderResponse { Id = order.Id, Status = order.Status.ToString(), Total = total };
    }
}
