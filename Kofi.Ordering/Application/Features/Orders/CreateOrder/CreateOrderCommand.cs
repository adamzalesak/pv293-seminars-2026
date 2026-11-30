namespace Kofi.Ordering.Application.Features.Orders.CreateOrder;

public record CreateOrderCommand
{
    public string CustomerName { get; init; } = "";
    public string Street { get; init; } = "";
    public string City { get; init; } = "";
    public string Zip { get; init; } = "";
    public List<CreateOrderItem> Items { get; init; } = new();
    public string? CouponCode { get; init; }
}
