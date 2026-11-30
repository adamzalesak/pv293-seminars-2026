namespace Kofi.Ordering.Application.Features.Orders.StartOrderPayment;

public record StartOrderPaymentCommand
{
    public Guid Id { get; init; }
    public string ReturnUrl { get; init; } = "";
}
