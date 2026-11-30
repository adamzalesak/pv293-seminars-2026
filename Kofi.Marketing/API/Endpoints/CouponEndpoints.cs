using Kofi.Marketing.Application.Features.Coupons.CheckCoupon;
using Kofi.Marketing.Application.Features.Coupons.GetCoupons;
using Kofi.Marketing.Application.Features.Coupons.GetMyCoupons;
using Kofi.Marketing.Application.Features.Coupons.InvalidateCoupon;
using Kofi.Marketing.Application.Features.Coupons.IssueCoupon;
using Kofi.Marketing.Application.Features.Coupons.UpdateCoupon;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine;

namespace Kofi.Marketing.API.Endpoints;

public static class CouponEndpoints
{
    public static void MapCouponEndpoints(this WebApplication app)
    {
        var coupons = app.MapGroup("/coupons").WithTags("Coupons").RequireAuthorization();

        coupons.MapGet("", async Task<Ok<List<CouponSummary>>> (IMessageBus bus) =>
                TypedResults.Ok(await bus.InvokeAsync<List<CouponSummary>>(new GetCouponsQuery())))
            .RequireAuthorization(Roles.Administrator);

        coupons.MapGet("/mine", async Task<Ok<List<MyCoupon>>> (IMessageBus bus) =>
                TypedResults.Ok(await bus.InvokeAsync<List<MyCoupon>>(new GetMyCouponsQuery())))
            .RequireAuthorization(Roles.Customer);

        coupons.MapGet("/{code}/check", async Task<Ok<CouponCheck>> (IMessageBus bus, string code) =>
                TypedResults.Ok(await bus.InvokeAsync<CouponCheck>(new CheckCouponQuery { Code = code })))
            .RequireAuthorization(Roles.Customer);

        coupons.MapPost("", async Task<Created<IssueCouponResponse>> (IMessageBus bus, IssueCouponCommand command) =>
            {
                var coupon = await bus.InvokeAsync<IssueCouponResponse>(command);
                return TypedResults.Created($"/coupons/{coupon.Id}", coupon);
            })
            .RequireAuthorization(Roles.Administrator);

        coupons.MapPut("/{id:guid}", async Task<NoContent> (IMessageBus bus, Guid id, UpdateCouponRequest request) =>
            {
                await bus.InvokeAsync(new UpdateCouponCommand
                    { Id = id, DiscountPercent = request.DiscountPercent, ExpiresAt = request.ExpiresAt });
                return TypedResults.NoContent();
            })
            .RequireAuthorization(Roles.Administrator);

        coupons.MapPost("/{id:guid}/invalidate", async Task<NoContent> (IMessageBus bus, Guid id) =>
            {
                await bus.InvokeAsync(new InvalidateCouponCommand { Id = id });
                return TypedResults.NoContent();
            })
            .RequireAuthorization(Roles.Administrator);
    }
}
