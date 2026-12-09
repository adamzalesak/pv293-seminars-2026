namespace Kofi.Warehouse.Contracts.Events;

// What is on the shelf of one product after a movement. Version is the
// version of the product's stream, so a reader that gets two levels out of
// order keeps the newer one.
public record StockLevelChangedIntegrationEvent(Guid ProductId, int Available, long Version);
