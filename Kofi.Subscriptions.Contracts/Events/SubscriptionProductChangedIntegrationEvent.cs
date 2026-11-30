namespace Kofi.Subscriptions.Contracts.Events;

public record SubscriptionProductChangedIntegrationEvent(Guid SubscriptionId, Guid ProductId, SubscriptionState Current)
   ;
