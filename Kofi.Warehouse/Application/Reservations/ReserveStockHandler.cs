using Kofi.Warehouse.Application.Persistence;
using Kofi.Warehouse.Contracts.Commands;
using Kofi.Warehouse.Contracts.Events;
using Kofi.Warehouse.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Warehouse.Application.Reservations;

// All lines or nothing. A saga gets the answer as a message, sent in the same
// transaction as the reservation; InvokeAsync gets it back as the reply.
public static class ReserveStockHandler
{
    public static async Task<object> Handle(ReserveStock command, WarehouseDbContext db, CancellationToken ct)
    {
        // The same request again gets the same answer.
        if (await db.Reservations.AnyAsync(r => r.Id == command.ReservationId, ct))
        {
            return new StockReservedIntegrationEvent(command.ReservationId);
        }

        var lines = command.Lines.GroupBy(l => l.ProductId)
            .Select(g => new ReservedLine(g.Key, new Quantity(g.Sum(l => l.Quantity)).Value))
            .ToList();
        var ids = lines.Select(l => l.ProductId).ToList();
        var products = await db.Products.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        if (lines.Any(l => !products.TryGetValue(l.ProductId, out var product) || product.StockQuantity < l.Quantity))
        {
            return new StockUnavailableIntegrationEvent(command.ReservationId, "Not enough stock");
        }

        foreach (var line in lines)
        {
            products[line.ProductId].Reserve(new Quantity(line.Quantity));
        }

        db.Reservations.Add(StockReservation.Create(command.ReservationId, lines));
        return new StockReservedIntegrationEvent(command.ReservationId);
    }
}
