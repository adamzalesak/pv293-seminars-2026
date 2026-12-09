using FluentValidation;
using Kofi.Catalog.Contracts.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine.Http;
using Wolverine.Persistence;

namespace Kofi.Catalog.Features;

public record ChangeProductPriceRequest
{
    public decimal Price { get; init; }
}

public class ChangeProductPriceValidator : AbstractValidator<ChangeProductPriceRequest>
{
    public ChangeProductPriceValidator()
    {
        RuleFor(c => c.Price).MustBeAPrice();
    }
}

public static class ChangeProductPriceEndpoint
{
    [WolverinePut("/products/{id}/price"), Authorize(Roles.Administrator), Tags("Products")]
    public static (NoContent, ProductChangedIntegrationEvent) Handle(ChangeProductPriceRequest request, [Entity] Product product)
    {
        product.Price = new Price(request.Price, "EUR");
        return (TypedResults.NoContent(), product.Changed());
    }
}
