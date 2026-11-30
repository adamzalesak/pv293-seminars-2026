namespace Kofi.Subscriptions.Contracts.Events;

public record DeliveryDueLine(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice, string Currency);
