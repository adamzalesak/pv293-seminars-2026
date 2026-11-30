namespace Kofi.Warehouse.Domain.Reservations;

// The goods put aside for one order or delivery, kept so that giving them
// back happens exactly once. Stored whole, as one JSON document.
public class StockReservation
{
    private StockReservation()
    {
    }

    public Guid Id { get; private set; }
    public bool IsReleased { get; private set; }
    public IReadOnlyList<ReservedLine> Lines { get; private set; } = [];

    public static StockReservation Create(Guid reservationId, IEnumerable<ReservedLine> lines) =>
        new() { Id = reservationId, Lines = lines.ToList() };

    // Returns the lines to put back, or none when they were already put back.
    public IReadOnlyList<ReservedLine> Release()
    {
        if (IsReleased)
        {
            return [];
        }

        IsReleased = true;
        return Lines;
    }
}
