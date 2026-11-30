namespace Kofi.Subscriptions.Application.Features.Subscriptions.ResumeSubscription;

public record ResumeSubscriptionCommand
{
    public Guid Id { get; init; }
    public DateOnly NextDeliveryOn { get; init; }
}
