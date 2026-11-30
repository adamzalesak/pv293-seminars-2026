namespace Kofi.Warehouse.Domain.Products;

public record StockReleased(Guid ReservationId, int Quantity);
