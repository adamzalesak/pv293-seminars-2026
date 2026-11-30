namespace Kofi.Subscriptions.Contracts.Events;

public record SubscriptionCancelledIntegrationEvent(Guid SubscriptionId, DateTime CancelledAt, SubscriptionState Current)
   ;
