using FluentValidation;
using Kofi.Catalog.Contracts.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine.Http;
using Wolverine.Persistence;

namespace Kofi.Catalog.Features;

// Price and stock have their own operations.
public record UpdateProductRequest
{
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    public DateOnly? RoastedOn { get; init; }
    public string? Origin { get; init; }
    public string? ImageUrl { get; init; }
}

public class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
    }
}

public static class UpdateProductEndpoint
{
    [WolverinePut("/products/{id}"), Authorize(Roles.Administrator), Tags("Products")]
    public static (NoContent, ProductChangedIntegrationEvent) Handle(UpdateProductRequest request, [Entity] Product product)
    {
        product.Name = request.Name;
        product.Description = request.Description;
        product.RoastedOn = request.RoastedOn;
        product.Origin = request.Origin;
        product.ImageUrl = request.ImageUrl;
        return (TypedResults.NoContent(), product.Changed());
    }
}
