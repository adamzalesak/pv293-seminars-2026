namespace Kofi.Ordering.Application.Features.Orders.GetOrders;

public record GetOrdersQuery
{
    public bool? OnlyPaid { get; init; }
    public DateTime? From { get; init; }
    public string? SortBy { get; init; }
}
