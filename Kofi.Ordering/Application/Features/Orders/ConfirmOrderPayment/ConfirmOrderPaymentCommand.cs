namespace Kofi.Ordering.Application.Features.Orders.ConfirmOrderPayment;

public record ConfirmOrderPaymentCommand
{
    public Guid Id { get; init; }
    public Guid PaymentId { get; init; }
}
