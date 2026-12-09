using System.Security.Claims;
using Kofi.Common.Auth;
using Kofi.Search.Index;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine.Http;

namespace Kofi.Search.Features;

// Products matching the text, the chosen origins, the price range and, if
// asked, only those in stock: one page of them in the given order, with the
// counts for the filters. Price is the key of a range, e.g. "10-20".
public record ProductQuery(
    string? Text,
    IReadOnlyList<string> Origins,
    string? Price,
    bool InStock,
    string? Sort,
    bool IncludeInactive,
    int Page,
    int PageSize);

public record ProductSummary
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required decimal Price { get; init; }

    // Null until the warehouse has told us.
    public int? StockQuantity { get; init; }
    public required bool IsActive { get; init; }
    public required string Status { get; init; }
    public required bool CanBeSold { get; init; }
    public required bool CanBeSubscribed { get; init; }
    public required int ActiveSubscriptionCount { get; init; }
    public DateOnly? RoastedOn { get; init; }
    public string? Origin { get; init; }
    public string? ImageUrl { get; init; }
}

public record OriginFacet
{
    public required string Origin { get; init; }
    public required int Count { get; init; }
}

public record PriceFacet
{
    public required string Key { get; init; }
    public decimal? From { get; init; }
    public decimal? To { get; init; }
    public required int Count { get; init; }
}

public record ProductListing
{
    public required List<ProductSummary> Items { get; init; }
    public required int Page { get; init; }
    public required int PageSize { get; init; }
    public required int TotalCount { get; init; }

    // How many products each filter would leave, for the text searched.
    public required List<OriginFacet> Origins { get; init; }
    public required List<PriceFacet> Prices { get; init; }
    public required int InStock { get; init; }
}

public static class SearchProductsEndpoint
{
    // The shop lists what is on sale; the administrator can ask for the rest.
    // Everything comes from the index: the product as Catalog last announced
    // it and the stock as Warehouse last announced it.
    [WolverineGet("/search/products"), Tags("Products")]
    public static async Task<Results<Ok<ProductListing>, ForbidHttpResult>> Handle(
        ClaimsPrincipal user, ProductIndex index, string? search, string[]? origin, string? price, bool? inStock,
        string? sort, int? page, int? pageSize, bool? includeInactive, CancellationToken ct)
    {
        if (includeInactive == true && !user.IsInRole(Roles.Administrator))
        {
            return TypedResults.Forbid();
        }

        return TypedResults.Ok(await index.Find(new ProductQuery(search, origin ?? [], price, inStock == true, sort,
            includeInactive == true, Math.Max(page ?? 1, 1), Math.Clamp(pageSize ?? 20, 1, 100)), ct));
    }
}
