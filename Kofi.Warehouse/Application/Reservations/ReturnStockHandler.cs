using Kofi.Warehouse.Contracts.Commands;
using Kofi.Warehouse.Domain.Products;
using Marten;

namespace Kofi.Warehouse.Application.Reservations;

public static class ReturnStockHandler
{
    public static async Task Handle(ReturnStock command, IDocumentSession session, CancellationToken ct)
    {
        foreach (var line in command.Lines)
        {
            var stream = await session.Events.FetchForWriting<Product>(line.ProductId, ct);
            stream.AppendOne(stream.Aggregate!.Release(command.OrderId, new Quantity(line.Quantity)));
        }
    }
}
