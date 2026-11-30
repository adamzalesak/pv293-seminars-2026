using Kofi.Common.Services;
using Kofi.Ordering.Application.Services;
using Kofi.Ordering.Domain.Orders;

namespace Kofi.Ordering.Infrastructure.Services;

public class OrderEmailService(IEmailTransport transport) : IOrderEmailService
{
    public async Task SendOrderConfirmation(Order order)
    {
        var itemsTotal = Pricing.CalculateItemsTotal(order.Items);
        var discount = Pricing.CalculateDiscount(itemsTotal, order.Coupon?.DiscountPercent);
        var shipping = Pricing.CalculateShipping(itemsTotal);
        var total = Pricing.CalculateTotal(itemsTotal, order.Coupon?.DiscountPercent);

        var body = $"""
                    Hello {order.CustomerName},

                    thank you for your order {order.Id}.

                    Items:     {itemsTotal:N2} EUR{(discount > 0 ? $"\nDiscount: -{discount:N2} EUR ({order.Coupon!.Code})" : "")}
                    Shipping:  {shipping:N2} EUR
                    Total:     {total:N2} EUR

                    Kofi
                    """;

        await transport.Send(order.CustomerEmail.Value, $"Your KoFI order {order.Id}", body);
    }

    public async Task SendOrderCancelled(Order order)
    {
        await transport.Send(order.CustomerEmail.Value, $"Order {order.Id} cancelled",
            $"Your order {order.Id} was cancelled.");
    }

    public async Task SendPaymentDeclined(Order order)
    {
        await transport.Send(order.CustomerEmail.Value, $"We could not charge your card for order {order.Id}",
            $"Your bank declined the payment for order {order.Id}. Please update your card; we will try again tomorrow.");
    }

    public async Task SendShippingNotification(Order order)
    {
        await transport.Send(order.CustomerEmail.Value, $"Order {order.Id} shipped",
            $"Your order {order.Id} has been shipped.");
    }
}
