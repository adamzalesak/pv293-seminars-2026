using Kofi.Catalog.Contracts.Events;
using Kofi.Catalog.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace Kofi.Catalog.Features;

// Sell-through: the shop sells what is left, but nobody subscribes any more.
public static class DiscontinueProductEndpoint
{
    public static async Task<Product?> Load(Guid id, CatalogDbContext db, CancellationToken ct) =>
        await db.Products.FindAsync([id], ct);

    public static ProblemDetails Before(Product? product) => product switch
    {
        null => new ProblemDetails { Status = StatusCodes.Status404NotFound, Title = "Not found" },
        { Status: not ProductStatus.Active } => new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Request cannot be processed",
            Detail = "Only an active product can be discontinued.",
        },
        _ => WolverineContinue.NoProblems,
    };

    [WolverinePost("/products/{id}/discontinue"), Authorize(Roles.Administrator), Tags("Products")]
    public static (NoContent, ProductChangedIntegrationEvent) Handle([NotBody] Product product)
    {
        product.Status = ProductStatus.Discontinued;
        return (TypedResults.NoContent(), product.Changed());
    }
}
