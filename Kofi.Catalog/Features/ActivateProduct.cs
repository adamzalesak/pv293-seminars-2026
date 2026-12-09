using Kofi.Catalog.Contracts.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine.Http;
using Wolverine.Persistence;

namespace Kofi.Catalog.Features;

public static class ActivateProductEndpoint
{
    [WolverinePost("/products/{id}/activate"), Authorize(Roles.Administrator), Tags("Products")]
    public static (NoContent, ProductChangedIntegrationEvent) Handle([Entity] Product product)
    {
        product.Status = ProductStatus.Active;
        return (TypedResults.NoContent(), product.Changed());
    }
}
