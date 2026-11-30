namespace Kofi.Ordering.Application.Features.Orders.GetOrderCountByStatus;

public record GetOrderCountByStatusQuery
{
    public string Status { get; init; } = "";
}
