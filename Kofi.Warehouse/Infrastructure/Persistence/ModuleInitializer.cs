using Kofi.Common.Bootstrap;
using Kofi.Warehouse.Application.Projections;
using Kofi.Warehouse.Domain.Products;
using Marten;

namespace Kofi.Warehouse.Infrastructure.Persistence;

internal sealed class ModuleInitializer(IDocumentStore store) : IModuleInitializer
{
    // Marten creates its own tables (mt_events, mt_streams, mt_doc_*) in the
    // warehouse schema.
    public async Task InitializeSchema(CancellationToken ct)
    {
        await store.Storage.ApplyAllConfiguredChangesToDatabaseAsync();

        // A snapshot is only a view of the events: built again from them, it
        // also covers every stream recorded before it existed.
        using var daemon = await store.BuildProjectionDaemonAsync();
        await daemon.RebuildProjectionAsync<Product>(ct);
        await daemon.RebuildProjectionAsync<StockOutHistory>(ct);
    }

    public async Task Seed(CancellationToken ct)
    {
        await using var session = store.LightweightSession();
        await DemoData.Seed(session, ct);
    }
}
