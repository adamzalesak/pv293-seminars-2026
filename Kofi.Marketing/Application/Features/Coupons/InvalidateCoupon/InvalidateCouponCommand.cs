namespace Kofi.Marketing.Application.Features.Coupons.InvalidateCoupon;

public record InvalidateCouponCommand
{
    public Guid Id { get; init; }
}
