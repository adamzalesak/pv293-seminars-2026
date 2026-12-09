namespace Kofi.Warehouse.Contracts.Commands;

// The answer to ReserveStock for a caller that waits for it.
public record StockReservationResult(Guid ReservationId, bool Reserved);
