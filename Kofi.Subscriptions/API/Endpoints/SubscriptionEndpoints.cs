using Kofi.Subscriptions.Application.Features.Subscriptions.ActivateSubscription;
using Kofi.Subscriptions.Application.Features.Subscriptions.AddDeliveryExtra;
using Kofi.Subscriptions.Application.Features.Subscriptions.CancelSubscription;
using Kofi.Subscriptions.Application.Features.Subscriptions.ChangePlan;
using Kofi.Subscriptions.Application.Features.Subscriptions.GetSubscription;
using Kofi.Subscriptions.Application.Features.Subscriptions.GetSubscriptions;
using Kofi.Subscriptions.Application.Features.Subscriptions.PauseSubscription;
using Kofi.Subscriptions.Application.Features.Subscriptions.PrepareDelivery;
using Kofi.Subscriptions.Application.Features.Subscriptions.ProcessDueDeliveries;
using Kofi.Subscriptions.Application.Features.Subscriptions.RemoveDeliveryExtra;
using Kofi.Subscriptions.Application.Features.Subscriptions.ResumeSubscription;
using Kofi.Subscriptions.Application.Features.Subscriptions.SkipDelivery;
using Kofi.Subscriptions.Application.Features.Subscriptions.Subscribe;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine;

namespace Kofi.Subscriptions.API.Endpoints;

public static class SubscriptionEndpoints
{
    public static void MapSubscriptionEndpoints(this WebApplication app)
    {
        var subscriptions = app.MapGroup("/subscriptions").WithTags("Subscriptions").RequireAuthorization();

        subscriptions.MapGet("", async Task<Ok<List<SubscriptionSummary>>> (IMessageBus bus) =>
            TypedResults.Ok(await bus.InvokeAsync<List<SubscriptionSummary>>(new GetSubscriptionsQuery())));
        subscriptions.MapGet("/{id:guid}", async Task<Results<Ok<SubscriptionDetail>, NotFound>> (IMessageBus bus, Guid id) =>
        {
            var detail = await bus.InvokeAsync<SubscriptionDetail?>(new GetSubscriptionQuery { Id = id });
            return detail == null ? TypedResults.NotFound() : TypedResults.Ok(detail);
        });
        subscriptions.MapPost("", async Task<Created<SubscribeResponse>> (IMessageBus bus, SubscribeCommand command) =>
            {
                var subscription = await bus.InvokeAsync<SubscribeResponse>(command);
                return TypedResults.Created($"/subscriptions/{subscription.Id}", subscription);
            })
            .RequireAuthorization(Roles.Customer);

        // The customer saves a card in Ordering first (/payment-card).
        subscriptions.MapPost("/{id:guid}/activate", async Task<Ok<ActivateSubscriptionResponse>> (IMessageBus bus, Guid id) =>
                TypedResults.Ok(await bus.InvokeAsync<ActivateSubscriptionResponse>(new ActivateSubscriptionCommand { Id = id })))
            .RequireAuthorization(Roles.Customer);

        // The same run Wolverine starts every day, by hand: for tests and support.
        subscriptions.MapPost("/process-due",
                async Task<Ok<ProcessDueDeliveriesResponse>> (DueDeliveryProcessor processor, CancellationToken ct) =>
                    TypedResults.Ok(await processor.Run(ct)))
            .RequireAuthorization(Roles.Administrator);

        subscriptions.MapPost("/{id:guid}/pause", async Task<Ok> (IMessageBus bus, Guid id) =>
            {
                await bus.InvokeAsync(new PauseSubscriptionCommand { Id = id });
                return TypedResults.Ok();
            })
            .RequireAuthorization(Roles.Customer);

        subscriptions.MapPost("/{id:guid}/resume", async Task<Ok> (IMessageBus bus, Guid id, ResumeSubscriptionRequest request) =>
            {
                await bus.InvokeAsync(new ResumeSubscriptionCommand { Id = id, NextDeliveryOn = request.NextDeliveryOn });
                return TypedResults.Ok();
            })
            .RequireAuthorization(Roles.Customer);

        subscriptions.MapPost("/{id:guid}/skip", async Task<Ok> (IMessageBus bus, Guid id) =>
            {
                await bus.InvokeAsync(new SkipDeliveryCommand { Id = id });
                return TypedResults.Ok();
            })
            .RequireAuthorization(Roles.Customer);

        subscriptions.MapPost("/{id:guid}/cancel", async Task<Ok> (IMessageBus bus, Guid id) =>
            {
                await bus.InvokeAsync(new CancelSubscriptionCommand { Id = id });
                return TypedResults.Ok();
            })
            .RequireAuthorization(Roles.Customer);

        subscriptions.MapPost("/{id:guid}/deliveries/{deliveryId:guid}/extras", async Task<Ok> (
                IMessageBus bus, Guid id, Guid deliveryId, AddDeliveryExtraRequest request) =>
            {
                await bus.InvokeAsync(new AddDeliveryExtraCommand
                {
                    SubscriptionId = id,
                    DeliveryId = deliveryId,
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                });

                return TypedResults.Ok();
            })
            .RequireAuthorization(Roles.Customer);
        subscriptions.MapDelete("/{id:guid}/deliveries/{deliveryId:guid}/extras/{productId:guid}", async Task<NoContent> (
                IMessageBus bus, Guid id, Guid deliveryId, Guid productId) =>
            {
                await bus.InvokeAsync(new RemoveDeliveryExtraCommand
                {
                    SubscriptionId = id,
                    DeliveryId = deliveryId,
                    ProductId = productId,
                });

                return TypedResults.NoContent();
            })
            .RequireAuthorization(Roles.Customer);
        subscriptions.MapPost("/{id:guid}/deliveries/{deliveryId:guid}/prepare", async Task<Ok> (
                IMessageBus bus, Guid id, Guid deliveryId) =>
            {
                await bus.InvokeAsync(new PrepareDeliveryCommand { SubscriptionId = id, DeliveryId = deliveryId });
                return TypedResults.Ok();
            })
            .RequireAuthorization(Roles.Administrator);

        subscriptions.MapPut("/{id:guid}/plan", async Task<NoContent> (IMessageBus bus, Guid id, ChangePlanRequest request) =>
            {
                await bus.InvokeAsync(new ChangePlanCommand
                {
                    Id = id,
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    IntervalDays = request.IntervalDays,
                });

                return TypedResults.NoContent();
            })
            .RequireAuthorization(Roles.Customer);
    }
}
