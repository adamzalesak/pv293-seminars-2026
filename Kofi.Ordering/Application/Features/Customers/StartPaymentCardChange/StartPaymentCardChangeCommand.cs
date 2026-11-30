namespace Kofi.Ordering.Application.Features.Customers.StartPaymentCardChange;

public record StartPaymentCardChangeCommand
{
    public string ReturnUrl { get; init; } = "";
}
