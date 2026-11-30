using Kofi.Common.Services;
using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Application.Services;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.Features.Orders.GetOrderDetail;

public static class GetOrderDetailHandler
{
    public static async Task<OrderDetail?> Handle(GetOrderDetailQuery query, OrderingDbContext db, ICurrentUser user,
        CancellationToken ct)
    {
        var detail = await db.Orders
            .Where(o => o.Id == query.Id && (user.CustomerId == null || o.CustomerId == user.CustomerId))
            .Select(o => new OrderDetail
            {
                Id = o.Id,
                CustomerName = o.CustomerName,
                CustomerEmail = o.CustomerEmail.Value,
                Street = o.ShippingAddress.Street,
                City = o.ShippingAddress.City,
                Zip = o.ShippingAddress.Zip,
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt,
                ItemsTotal = o.Items.Sum(i => i.UnitPrice.Amount * i.Quantity.Value),
                CouponCode = o.Coupon != null ? o.Coupon.Code : null,
                DiscountPercent = o.Coupon != null ? o.Coupon.DiscountPercent : (int?)null,
                Discount = 0,
                Shipping = 0,
                Total = 0,
                Items = o.Items.Select(i => new OrderDetailItem
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        UnitPrice = i.UnitPrice.Amount,
                        Currency = i.UnitPrice.Currency,
                        Quantity = i.Quantity.Value
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);
        if (detail == null)
        {
            return null;
        }

        return detail with
        {
            Discount = Pricing.CalculateDiscount(detail.ItemsTotal, detail.DiscountPercent),
            Shipping = Pricing.CalculateShipping(detail.ItemsTotal),
            Total = Pricing.CalculateTotal(detail.ItemsTotal, detail.DiscountPercent)
        };
    }
}
