using JasperFx.Events;
using Kofi.Warehouse.Contracts.Commands;
using Kofi.Warehouse.Contracts.Events;
using Kofi.Warehouse.Domain.Products;
using Kofi.Warehouse.Domain.Reservations;
using Marten;
using Wolverine;

namespace Kofi.Warehouse.Application.Reservations;

// All lines or nothing. A saga or an order gets the answer as a message, sent
// in the same transaction as the reservation; InvokeAsync gets the result back
// as the reply. Nobody handles the result, so without a caller waiting for it
// it goes nowhere.
public static class ReserveStockHandler
{
    public static async Task<(StockReservationResult, object, OutgoingMessages)> Handle(ReserveStock command, IDocumentSession session,
        CancellationToken ct)
    {
        // The same request again gets the same answer.
        if (await session.LoadAsync<StockReservation>(command.ReservationId, ct) != null)
        {
            return Reserved(command.ReservationId, []);
        }

        var lines = command.Lines.GroupBy(l => l.ProductId)
            .Select(g => new ReservedLine(g.Key, new Quantity(g.Sum(l => l.Quantity)).Value))
            .ToList();

        var streams = new List<(IEventStream<Product> Stream, ReservedLine Line)>();
        foreach (var line in lines)
        {
            var stream = await session.Events.FetchForWriting<Product>(line.ProductId, ct);
            if (stream.Aggregate is not { } product || product.StockQuantity < line.Quantity)
            {
                return (new StockReservationResult(command.ReservationId, false),
                    new StockUnavailableIntegrationEvent(command.ReservationId, "Not enough stock"), []);
            }

            streams.Add((stream, line));
        }

        var levels = new OutgoingMessages();
        foreach (var (stream, line) in streams)
        {
            levels.Add(stream.Append(stream.Aggregate!.Reserve(command.ReservationId, new Quantity(line.Quantity))));
        }

        session.Store(StockReservation.Create(command.ReservationId, lines));
        return Reserved(command.ReservationId, levels);
    }

    private static (StockReservationResult, object, OutgoingMessages) Reserved(Guid reservationId,
        OutgoingMessages levels) =>
        (new StockReservationResult(reservationId, true), new StockReservedIntegrationEvent(reservationId), levels);
}
