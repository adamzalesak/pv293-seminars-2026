using Kofi.Warehouse.Contracts.Commands;
using Kofi.Warehouse.Domain.Products;
using Marten;
using Wolverine;

namespace Kofi.Warehouse.Application.Reservations;

public static class ReturnStockHandler
{
    public static async Task<OutgoingMessages> Handle(ReturnStock command, IDocumentSession session, CancellationToken ct)
    {
        // One movement per product: an order may have the same product on two
        // lines, and each movement announces the level it leaves.
        var levels = new OutgoingMessages();
        foreach (var line in command.Lines.GroupBy(l => l.ProductId))
        {
            var stream = await session.Events.FetchForWriting<Product>(line.Key, ct);
            levels.Add(stream.Append(stream.Aggregate!.Release(command.OrderId, new Quantity(line.Sum(l => l.Quantity)))));
        }

        return levels;
    }
}
