namespace Kofi.Warehouse.Contracts.Commands;

// Put aside the goods of one order or delivery, all lines or nothing. The
// same reservation asked for again gets the same answer: a caller that waits
// gets StockReservationResult, and StockReservedIntegrationEvent or
// StockUnavailableIntegrationEvent is published either way.
public record ReserveStock(Guid ReservationId, IReadOnlyList<StockLine> Lines);
