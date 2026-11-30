namespace Kofi.Warehouse.Domain.Products;

// The reservation is an order's or a delivery's id: a reference, never a name.
public record StockReserved(Guid ReservationId, int Quantity);
