namespace Kofi.Ordering.Application.Features.Customers.ConfirmPaymentCardChange;

public record ConfirmPaymentCardChangeCommand
{
    public Guid SetupId { get; init; }
}
