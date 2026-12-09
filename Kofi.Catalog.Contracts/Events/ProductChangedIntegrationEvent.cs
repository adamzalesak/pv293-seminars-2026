namespace Kofi.Catalog.Contracts.Events;

// The whole product as it is after a change. Version grows with every change,
// so a reader that gets two snapshots out of order keeps the newer one.
// Whether it can be sold or subscribed is decided here, not by the reader.
public record ProductChangedIntegrationEvent(
    Guid ProductId,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    string Status,
    bool CanBeSold,
    bool CanBeSubscribed,
    string? Origin,
    DateOnly? RoastedOn,
    string? ImageUrl,
    int ActiveSubscriptionCount,
    int Version);
