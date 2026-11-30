namespace Kofi.Warehouse.Contracts.Commands;

// Give back what one reservation put aside. Asking twice gives back once;
// the answer is StockReleasedIntegrationEvent.
public record ReleaseStock(Guid ReservationId);
