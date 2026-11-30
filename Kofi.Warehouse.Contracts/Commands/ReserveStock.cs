namespace Kofi.Warehouse.Contracts.Commands;

// Put aside the goods of one order or delivery, all lines or nothing. The
// same reservation asked for again gets the same answer:
// StockReservedIntegrationEvent or StockUnavailableIntegrationEvent.
public record ReserveStock(Guid ReservationId, IReadOnlyList<StockLine> Lines);
