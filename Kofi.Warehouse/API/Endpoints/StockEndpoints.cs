using Kofi.Warehouse.Application.Features.Products.ChangeShelfLocation;
using Kofi.Warehouse.Application.Features.Products.GetStock;
using Kofi.Warehouse.Application.Features.Products.GetStockOuts;
using Kofi.Warehouse.Application.Features.Products.RestockProduct;
using Kofi.Warehouse.Application.Features.Valuation.GetStockValuation;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine;

namespace Kofi.Warehouse.API.Endpoints;

public static class StockEndpoints
{
    public static void MapStockEndpoints(this WebApplication app)
    {
        var products = app.MapGroup("/products").WithTags("Products");
        products.MapPost("/{id:guid}/restock", async Task<NoContent> (
                IMessageBus bus, Guid id, RestockProductRequest request) =>
            {
                await bus.InvokeAsync(new RestockProductCommand { Id = id, Quantity = request.Quantity, UnitCost = request.UnitCost });
                return TypedResults.NoContent();
            })
            .RequireAuthorization(Roles.Administrator);

        products.MapPut("/{id:guid}/shelf-location", async Task<NoContent> (
                IMessageBus bus, Guid id, ChangeShelfLocationRequest request) =>
            {
                await bus.InvokeAsync(new ChangeShelfLocationCommand { Id = id, ShelfLocation = request.ShelfLocation });
                return TypedResults.NoContent();
            })
            .RequireAuthorization(Roles.Administrator);

        var warehouse = app.MapGroup("/warehouse").WithTags("Warehouse").RequireAuthorization(Roles.Administrator);

        // What is on the shelves now, per product.
        warehouse.MapGet("/stock", async Task<Ok<StockResponse>> (IMessageBus bus) =>
            TypedResults.Ok(await bus.InvokeAsync<StockResponse>(new GetStockQuery())));

        warehouse.MapGet("/products/{id:guid}/stock", async Task<Ok<StockItem>> (IMessageBus bus, Guid id) =>
            TypedResults.Ok((await bus.InvokeAsync<StockResponse>(new GetStockQuery { Id = id })).Items.Single()));

        // The stock and its value at any moment since the stream began; now without "at".
        warehouse.MapGet("/valuation", async Task<Ok<StockValuationResponse>> (IMessageBus bus, DateTime? at) =>
            TypedResults.Ok(await bus.InvokeAsync<StockValuationResponse>(new GetStockValuationQuery { At = at })));

        warehouse.MapGet("/products/{id:guid}/stock-outs", async Task<Ok<StockOutsResponse>> (IMessageBus bus, Guid id) =>
            TypedResults.Ok(await bus.InvokeAsync<StockOutsResponse>(new GetStockOutsQuery { Id = id })));
    }
}
