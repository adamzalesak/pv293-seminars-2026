namespace Kofi.Warehouse.Contracts.Events;

public record StockUnavailableIntegrationEvent(Guid ReservationId, string Reason);
