using Kofi.Catalog.Contracts.Queries;
using Kofi.Catalog.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Catalog.PublicQueries;

// Other modules ask through a message: the query runs in a transaction of its
// own, never in theirs.
public static class GetProductInfoHandler
{
    public static Task<ProductInfo?> Handle(GetProductInfo query, CatalogDbContext db, CancellationToken ct) => db.Products
        .Where(p => p.Id == query.ProductId)
        .Select(p => new ProductInfo(p.Id, p.Name, p.Price.Amount, p.Price.Currency,
            p.Status == ProductStatus.Active || p.Status == ProductStatus.Discontinued, p.Status == ProductStatus.Active))
        .FirstOrDefaultAsync(ct);
}
