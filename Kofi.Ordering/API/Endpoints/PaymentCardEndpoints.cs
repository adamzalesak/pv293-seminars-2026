using Kofi.Ordering.Application.Features.Customers.ConfirmPaymentCardChange;
using Kofi.Ordering.Application.Features.Customers.GetPaymentCard;
using Kofi.Ordering.Application.Features.Customers.StartPaymentCardChange;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine;

namespace Kofi.Ordering.API.Endpoints;

// The signed-in customer's saved card, which all their subscriptions are charged to.
public static class PaymentCardEndpoints
{
    public static void MapPaymentCardEndpoints(this WebApplication app)
    {
        var card = app.MapGroup("/payment-card").WithTags("Payment card");

        card.MapGet("", async Task<Ok<PaymentCard>> (IMessageBus bus) =>
                TypedResults.Ok(await bus.InvokeAsync<PaymentCard>(new GetPaymentCardQuery())))
            .RequireAuthorization(Roles.Customer);

        card.MapPost("/setup", async Task<Ok<StartPaymentCardChangeResponse>> (IMessageBus bus, HttpRequest http) =>
            {
                // The provider sends the customer back here when they are done.
                var setup = await bus.InvokeAsync<StartPaymentCardChangeResponse>(new StartPaymentCardChangeCommand
                {
                    ReturnUrl = $"{http.Scheme}://{http.Host}/payment-card/return",
                });

                return TypedResults.Ok(setup);
            })
            .RequireAuthorization(Roles.Customer);

        // Like an order's payment return: open, and trusting nothing but the
        // provider itself.
        card.MapGet("/return", async Task<Ok<ConfirmPaymentCardChangeResponse>> (IMessageBus bus, Guid setupId) =>
                TypedResults.Ok(await bus.InvokeAsync<ConfirmPaymentCardChangeResponse>(new ConfirmPaymentCardChangeCommand { SetupId = setupId })))
            .AllowAnonymous();
    }
}
