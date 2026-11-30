namespace Kofi.Ordering.Contracts.Queries;

public record CustomerNames(IReadOnlyDictionary<Guid, string> Names);
