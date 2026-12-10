using Kofi.Warehouse.Contracts.Queries;
using Wolverine;

namespace Kofi.Catalog.Features;

// The warehouse may be out of reach (ADR-0016). Without its answer within a
// second the stock is unknown, which is not none: the product can still be
// ordered, and the reservation decides. A question nobody waits for any more
// expires, so the warehouse does not answer it when it is back.
public static class StockLevels
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(1);

    public static async Task<AvailableStock?> Of(IMessageBus bus, IReadOnlyList<Guid> productIds, CancellationToken ct)
    {
        try
        {
            return await bus.InvokeAsync<AvailableStock>(new GetAvailableStock(productIds),
                new DeliveryOptions { DeliverWithin = Wait }, ct, Wait);
        }
        catch (TimeoutException)
        {
            return null;
        }
    }
}
