using Kofi.Ordering.Application.Features.Orders.AddItemToOrder;
using Kofi.Ordering.Application.Features.Orders.CancelOrder;
using Kofi.Ordering.Application.Features.Orders.ConfirmOrderPayment;
using Kofi.Ordering.Application.Features.Orders.CreateOrder;
using Kofi.Ordering.Application.Features.Orders.ExportOrders;
using Kofi.Ordering.Application.Features.Orders.GetOrderCountByStatus;
using Kofi.Ordering.Application.Features.Orders.GetOrderDetail;
using Kofi.Ordering.Application.Features.Orders.GetOrders;
using Kofi.Ordering.Application.Features.Orders.MarkOrderShipped;
using Kofi.Ordering.Application.Features.Orders.RemoveItemFromOrder;
using Kofi.Ordering.Application.Features.Orders.SendOrderConfirmation;
using Kofi.Ordering.Application.Features.Orders.StartOrderPayment;
using Kofi.Ordering.Application.Features.Orders.UpdateShippingAddress;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine;

namespace Kofi.Ordering.API.Endpoints;

public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this WebApplication app)
    {
        var orders = app.MapGroup("/orders").WithTags("Orders").RequireAuthorization();

        orders.MapGet("", async Task<Ok<List<OrderSummary>>> (
                IMessageBus bus, bool? onlyPaid, DateTime? from, string? sortBy) =>
            TypedResults.Ok(await bus.InvokeAsync<List<OrderSummary>>(new GetOrdersQuery
            {
                OnlyPaid = onlyPaid,
                From = from,
                SortBy = sortBy,
            })));

        orders.MapGet("/export", async Task<ContentHttpResult> (IMessageBus bus, DateTime? from) =>
                TypedResults.Text(await bus.InvokeAsync<string>(new ExportOrdersQuery { From = from }), "text/csv"))
            .RequireAuthorization(Roles.Administrator);

        orders.MapGet("/stats/{status}", async Task<Ok<OrderCountResponse>> (IMessageBus bus, string status) =>
                TypedResults.Ok(new OrderCountResponse(
                    status, await bus.InvokeAsync<int>(new GetOrderCountByStatusQuery { Status = status }))))
            .RequireAuthorization(Roles.Administrator);

        orders.MapGet("/{id:guid}", async Task<Results<Ok<OrderDetail>, NotFound>> (IMessageBus bus, Guid id) =>
        {
            var detail = await bus.InvokeAsync<OrderDetail?>(new GetOrderDetailQuery { Id = id });
            return detail == null ? TypedResults.NotFound() : TypedResults.Ok(detail);
        });

        orders.MapPost("", async Task<Created<CreateOrderResponse>> (IMessageBus bus, CreateOrderCommand command) =>
            {
                var order = await bus.InvokeAsync<CreateOrderResponse>(command);
                return TypedResults.Created($"/orders/{order.Id}", order);
            })
            .RequireAuthorization(Roles.Customer);

        orders.MapPost("/{id:guid}/cancel", async Task<Ok> (IMessageBus bus, Guid id) =>
            {
                await bus.InvokeAsync(new CancelOrderCommand { Id = id });
                return TypedResults.Ok();
            })
            .RequireAuthorization(Roles.Administrator);

        orders.MapPost("/{id:guid}/pay", async Task<Ok<StartOrderPaymentResponse>> (
                IMessageBus bus, Guid id, HttpRequest http) =>
            {
                // The provider sends the customer back here when they are done.
                var payment = await bus.InvokeAsync<StartOrderPaymentResponse>(new StartOrderPaymentCommand
                {
                    Id = id,
                    ReturnUrl = $"{http.Scheme}://{http.Host}/orders/{id}/payment-return",
                });

                return TypedResults.Ok(payment);
            })
            .RequireAuthorization(Roles.Customer);

        // The provider's page redirects the browser here without our token,
        // so the endpoint is open and trusts nothing but the provider itself.
        orders.MapGet("/{id:guid}/payment-return",
                async Task<Ok<ConfirmOrderPaymentResponse>> (IMessageBus bus, Guid id, Guid paymentId) =>
                    TypedResults.Ok(await bus.InvokeAsync<ConfirmOrderPaymentResponse>(new ConfirmOrderPaymentCommand { Id = id, PaymentId = paymentId })))
            .AllowAnonymous();

        orders.MapPost("/{id:guid}/ship", async Task<Ok> (IMessageBus bus, Guid id) =>
            {
                await bus.InvokeAsync(new MarkOrderShippedCommand { Id = id });
                return TypedResults.Ok();
            })
            .RequireAuthorization(Roles.Administrator);

        orders.MapPut("/{id:guid}/address", async Task<NoContent> (
                IMessageBus bus, Guid id, UpdateShippingAddressRequest request) =>
            {
                await bus.InvokeAsync(new UpdateShippingAddressCommand
                {
                    Id = id,
                    Street = request.Street,
                    City = request.City,
                    Zip = request.Zip,
                });

                return TypedResults.NoContent();
            })
            .RequireAuthorization(Roles.Administrator);

        orders.MapPost("/{id:guid}/items", async Task<Ok> (
                IMessageBus bus, Guid id, AddItemToOrderRequest request) =>
            {
                await bus.InvokeAsync(new AddItemToOrderCommand
                {
                    OrderId = id,
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                });

                return TypedResults.Ok();
            })
            .RequireAuthorization(Roles.Administrator);

        orders.MapDelete("/{id:guid}/items/{itemId:guid}", async Task<NoContent> (
                IMessageBus bus, Guid id, Guid itemId) =>
            {
                await bus.InvokeAsync(new RemoveItemFromOrderCommand { OrderId = id, OrderItemId = itemId });
                return TypedResults.NoContent();
            })
            .RequireAuthorization(Roles.Administrator);

        orders.MapPost("/{id:guid}/resend-confirmation", async Task<Ok> (IMessageBus bus, Guid id) =>
            {
                await bus.InvokeAsync(new SendOrderConfirmationCommand { Id = id });
                return TypedResults.Ok();
            })
            .RequireAuthorization(Roles.Administrator);
    }
}
