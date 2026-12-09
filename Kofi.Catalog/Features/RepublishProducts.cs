using Kofi.Catalog.Contracts.Commands;
using Kofi.Catalog.Persistence;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Kofi.Catalog.Features;

// Sends the current snapshot of every product again, without changing its
// version: a reader that starts empty, like the search index, fills up; one
// that already has a snapshot keeps it.
public static class RepublishProductsHandler
{
    public static async Task<OutgoingMessages> Handle(RepublishProducts command, CatalogDbContext db, CancellationToken ct)
    {
        var products = await db.Products.AsNoTracking().ToListAsync(ct);

        var snapshots = new OutgoingMessages();
        snapshots.AddRange(products.Select(p => p.Snapshot()));
        return snapshots;
    }
}
