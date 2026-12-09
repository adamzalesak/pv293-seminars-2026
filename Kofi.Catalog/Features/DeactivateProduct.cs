using Kofi.Catalog.Contracts.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine.Http;
using Wolverine.Persistence;

namespace Kofi.Catalog.Features;

public static class DeactivateProductEndpoint
{
    [WolverinePost("/products/{id}/deactivate"), Authorize(Roles.Administrator), Tags("Products")]
    public static (NoContent, ProductChangedIntegrationEvent) Handle([Entity] Product product)
    {
        product.Status = ProductStatus.Inactive;
        return (TypedResults.NoContent(), product.Changed());
    }
}
