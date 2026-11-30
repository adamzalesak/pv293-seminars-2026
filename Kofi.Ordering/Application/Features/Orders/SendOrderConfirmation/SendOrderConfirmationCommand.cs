namespace Kofi.Ordering.Application.Features.Orders.SendOrderConfirmation;

public record SendOrderConfirmationCommand
{
    public Guid Id { get; init; }
}
