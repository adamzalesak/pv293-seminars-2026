using Kofi.Common.Bootstrap;

namespace Kofi.Search.Index;

// The index with its analyzer exists before the first message is handled;
// otherwise OpenSearch would create a plain one on the first write.
internal sealed class ModuleInitializer(ProductIndex index) : IModuleInitializer
{
    public Task InitializeSchema(CancellationToken ct) => index.EnsureCreated(ct);

    public Task Seed(CancellationToken ct) => Task.CompletedTask;
}
