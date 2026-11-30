using Kofi.Catalog.Persistence;
using Kofi.Warehouse.Contracts.Queries;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;
using Wolverine;

namespace Kofi.Catalog.Features;

public record ProductDetail
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required decimal Price { get; init; }
    public required int StockQuantity { get; init; }
    public required bool IsActive { get; init; }
    public required string Status { get; init; }
    public required bool CanBeSold { get; init; }
    public required bool CanBeSubscribed { get; init; }
    public required int ActiveSubscriptionCount { get; init; }
    public DateOnly? RoastedOn { get; init; }
    public string? Origin { get; init; }
    public string? ImageUrl { get; init; }
}

public static class GetProductEndpoint
{
    [WolverineGet("/products/{id}"), Tags("Products")]
    public static async Task<Results<Ok<ProductDetail>, NotFound>> Handle(Guid id, CatalogDbContext db, IMessageBus bus,
        CancellationToken ct)
    {
        var detail = await db.Products
            .Where(p => p.Id == id)
            .Select(p => new ProductDetail
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price.Amount,
                StockQuantity = 0,
                IsActive = p.Status == ProductStatus.Active || p.Status == ProductStatus.Discontinued,
                Status = p.Status.ToString(),
                CanBeSold = p.Status == ProductStatus.Active || p.Status == ProductStatus.Discontinued,
                CanBeSubscribed = p.Status == ProductStatus.Active,
                ActiveSubscriptionCount = db.ProductSubscriptions.Count(s => s.ProductId == p.Id && s.IsActive),
                RoastedOn = p.RoastedOn,
                Origin = p.Origin,
                ImageUrl = p.ImageUrl
            })
            .FirstOrDefaultAsync(ct);

        if (detail is null)
        {
            return TypedResults.NotFound();
        }

        var stock = await bus.InvokeAsync<AvailableStock>(new GetAvailableStock([detail.Id]), ct);
        return TypedResults.Ok(detail with { StockQuantity = stock.Of(detail.Id) });
    }
}
