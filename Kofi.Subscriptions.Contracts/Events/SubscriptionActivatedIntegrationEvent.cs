namespace Kofi.Subscriptions.Contracts.Events;

public record SubscriptionActivatedIntegrationEvent(
    Guid SubscriptionId, Guid CustomerId, Guid ProductId, DateTime ActivatedAt, SubscriptionState Current)
   ;
