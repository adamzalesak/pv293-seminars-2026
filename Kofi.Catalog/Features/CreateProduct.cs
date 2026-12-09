using FluentValidation;
using Kofi.Catalog.Contracts.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine.Http;
using Wolverine.Persistence;

namespace Kofi.Catalog.Features;

// Stock is Warehouse's: a new product starts with an empty shelf.
public record CreateProductRequest
{
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    public decimal Price { get; init; }
    public DateOnly? RoastedOn { get; init; }
    public string? Origin { get; init; }
    public string? ImageUrl { get; init; }
}

public record CreateProductResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
}

public class CreateProductValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
        RuleFor(c => c.Price).MustBeAPrice();
    }
}

public static class CreateProductEndpoint
{
    [WolverinePost("/products"), Authorize(Roles.Administrator), Tags("Products")]
    public static (Created<CreateProductResponse>, Insert<Product>, ProductCreatedIntegrationEvent, ProductChangedIntegrationEvent) Handle(
        CreateProductRequest request)
    {
        // A new product is prepared as a draft before it goes on sale.
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Price = new Price(request.Price, "EUR"),
            Status = ProductStatus.Draft,
            RoastedOn = request.RoastedOn,
            Origin = request.Origin,
            ImageUrl = request.ImageUrl,
        };

        return (
            TypedResults.Created($"/products/{product.Id}", new CreateProductResponse { Id = product.Id, Name = product.Name }),
            Storage.Insert(product),
            new ProductCreatedIntegrationEvent(product.Id),
            product.Snapshot());
    }
}
