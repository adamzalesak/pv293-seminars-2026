using JasperFx.Events;
using Kofi.Warehouse.Contracts.Events;
using Kofi.Warehouse.Domain.Products;

namespace Kofi.Warehouse.Application;

// Every movement of stock is appended this way, so the shop hears the level
// it leaves, in the same transaction.
public static class StockMovements
{
    public static StockLevelChangedIntegrationEvent Append(this IEventStream<Product> stream, StockReceived received) =>
        Appended(stream, received, stream.Aggregate!.Apply(received));

    public static StockLevelChangedIntegrationEvent Append(this IEventStream<Product> stream, StockReserved reserved) =>
        Appended(stream, reserved, stream.Aggregate!.Apply(reserved));

    public static StockLevelChangedIntegrationEvent Append(this IEventStream<Product> stream, StockReleased released) =>
        Appended(stream, released, stream.Aggregate!.Apply(released));

    private static StockLevelChangedIntegrationEvent Appended(IEventStream<Product> stream, object movement, Product after)
    {
        stream.AppendOne(movement);
        return new(stream.Id, after.StockQuantity, stream.StartingVersion.GetValueOrDefault() + 1);
    }
}
