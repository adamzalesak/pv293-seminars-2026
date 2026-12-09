using Kofi.Catalog.Contracts.Commands;
using Kofi.Warehouse.Contracts.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine;

namespace Kofi.Search.Index;

// An index without products asks Catalog for every product once the
// messaging runs, one without stock asks Warehouse. The broker forgets
// a message once it is handled, so the past cannot be replayed from it;
// the owners send what they have now instead.
internal sealed class Backfill(IServiceProvider services, IHostApplicationLifetime lifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        var started = new TaskCompletionSource();
        await using var registration = lifetime.ApplicationStarted.Register(() => started.TrySetResult());
        await started.Task.WaitAsync(ct);

        using var scope = services.CreateScope();
        var index = scope.ServiceProvider.GetRequiredService<ProductIndex>();
        var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
        if (await index.CountWith(ProductIndex.ProductVersion, ct) == 0)
        {
            await bus.SendAsync(new RepublishProducts());
        }

        if (await index.CountWith(ProductIndex.StockVersion, ct) == 0)
        {
            await bus.SendAsync(new RepublishStockLevels());
        }
    }
}
