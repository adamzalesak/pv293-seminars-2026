using Kofi.Warehouse.Application.Features.Products.ChangeShelfLocation;
using Kofi.Warehouse.Application.Features.Products.RestockProduct;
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
                await bus.InvokeAsync(new RestockProductCommand { Id = id, Quantity = request.Quantity });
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
    }
}
