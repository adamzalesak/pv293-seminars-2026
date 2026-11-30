namespace Kofi.Ordering.Application.Features.Orders.ExportOrders;

public record ExportOrdersQuery
{
    public DateTime? From { get; init; }
}
