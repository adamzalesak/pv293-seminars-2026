namespace Kofi.Subscriptions.Application.Features.Subscriptions.ChangePlan;

public record ChangePlanCommand
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public int IntervalDays { get; init; }
}
