using System.Security.Claims;
using Kofi.Catalog.Persistence;
using Kofi.Common.Abstractions;
using Kofi.Warehouse.Contracts.Queries;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;
using Wolverine;

namespace Kofi.Catalog.Features;

public record ProductSummary
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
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

public static class SearchProductsEndpoint
{
    // The shop lists what is on sale; the administrator can ask for the rest.
    [WolverineGet("/products"), Tags("Products")]
    public static async Task<Results<Ok<PagedResult<ProductSummary>>, ForbidHttpResult>> Handle(
        ClaimsPrincipal user, CatalogDbContext db, IMessageBus bus, string? search, string? sort, int? page,
        int? pageSize, bool? includeInactive, CancellationToken ct)
    {
        if (includeInactive == true && !user.IsInRole(Roles.Administrator))
        {
            return TypedResults.Forbid();
        }

        var pageNumber = Math.Max(page ?? 1, 1);
        var size = Math.Clamp(pageSize ?? 20, 1, 100);
        var q = db.Products.AsQueryable();

        if (includeInactive != true)
        {
            q = q.Where(p => p.Status == ProductStatus.Active || p.Status == ProductStatus.Discontinued);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            q = q.Where(p => EF.Functions.ILike(p.Name, "%" + search + "%") || EF.Functions.ILike(p.Description, "%" + search + "%"));
        }

        q = sort switch
        {
            "price" => q.OrderBy(p => p.Price.Amount),
            "price_desc" => q.OrderByDescending(p => p.Price.Amount),
            "popular" => q.OrderByDescending(p => db.ProductSubscriptions.Count(s => s.ProductId == p.Id && s.IsActive)).ThenBy(p => p.Name),
            _ => q.OrderBy(p => p.Name)
        };
        var count = await q.CountAsync(ct);
        var rows = await q.Skip((pageNumber - 1) * size)
            .Take(size)
            .Select(p => new ProductSummary
            {
                Id = p.Id,
                Name = p.Name,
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
            .ToListAsync(ct);
        var stock = await bus.InvokeAsync<AvailableStock>(new GetAvailableStock(rows.Select(p => p.Id).ToList()), ct);
        rows = rows.Select(p => p with { StockQuantity = stock.Of(p.Id) }).ToList();

        return TypedResults.Ok(new PagedResult<ProductSummary> { Items = rows, Page = pageNumber, PageSize = size, TotalCount = count });
    }
}
