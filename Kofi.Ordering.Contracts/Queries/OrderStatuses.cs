namespace Kofi.Ordering.Contracts.Queries;

public record OrderStatuses(IReadOnlyDictionary<Guid, string> Statuses);
