using Kofi.Warehouse.Contracts.Commands;
using Kofi.Warehouse.Contracts.Events;
using Kofi.Warehouse.Domain.Products;
using Kofi.Warehouse.Domain.Reservations;
using Marten;
using Wolverine;

namespace Kofi.Warehouse.Application.Reservations;

// The compensating action for ReserveStock: a new step that puts the goods
// back, not an undo of the old one.
public static class ReleaseStockHandler
{
    public static async Task<(StockReleasedIntegrationEvent, OutgoingMessages)> Handle(ReleaseStock command,
        IDocumentSession session, CancellationToken ct)
    {
        var levels = new OutgoingMessages();
        var reservation = await session.LoadAsync<StockReservation>(command.ReservationId, ct);

        if (reservation != null)
        {
            foreach (var line in reservation.Release())
            {
                var stream = await session.Events.FetchForWriting<Product>(line.ProductId, ct);
                levels.Add(stream.Append(stream.Aggregate!.Release(reservation.Id, new Quantity(line.Quantity))));
            }

            session.Store(reservation);
        }

        return (new StockReleasedIntegrationEvent(command.ReservationId), levels);
    }
}
