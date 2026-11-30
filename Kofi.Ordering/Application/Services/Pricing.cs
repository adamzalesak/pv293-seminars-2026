using Kofi.Ordering.Domain.Orders;

namespace Kofi.Ordering.Application.Services;

public static class Pricing
{
    public const decimal ShippingFee = 4.99m;
    public const decimal FreeShippingFrom = 50m;

    public static decimal CalculateItemsTotal(IReadOnlyList<OrderItem> items)
    {
        decimal total = 0;

        foreach (var item in items)
        {
            total = total + item.UnitPrice.Amount * item.Quantity.Value;
        }

        return total;
    }

    public static decimal CalculateShipping(decimal itemsTotal)
    {
        if (itemsTotal >= FreeShippingFrom)
        {
            return 0;
        }

        return ShippingFee;
    }

    // A coupon discounts the items, not the shipping. Free shipping still
    // depends on the items before the discount.
    public static decimal CalculateDiscount(decimal itemsTotal, int? discountPercent) =>
        discountPercent is { } percent ? Math.Round(itemsTotal * percent / 100m, 2) : 0;

    public static decimal CalculateTotal(decimal itemsTotal, int? discountPercent) =>
        Math.Round(itemsTotal - CalculateDiscount(itemsTotal, discountPercent) + CalculateShipping(itemsTotal), 2);
}
