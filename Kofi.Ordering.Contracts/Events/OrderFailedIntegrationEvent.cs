namespace Kofi.Ordering.Contracts.Events;

// No order could be placed for a subscription delivery.
public record OrderFailedIntegrationEvent(Guid DeliveryId, string Reason);
