namespace Kofi.Ordering.Contracts.Queries;

// Answered with OrderStatuses.
public record GetOrderStatuses(IReadOnlyList<Guid> OrderIds);
