namespace Kofi.Ordering.Contracts.Events;

// DeliveryId is set when the order was for a subscription delivery.
public record OrderCancelledIntegrationEvent(Guid OrderId, Guid? DeliveryId, string Reason);
