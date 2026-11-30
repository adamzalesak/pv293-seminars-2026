namespace Kofi.Ordering.Contracts.Queries;

// Answered with CustomerNames.
public record GetCustomerNames(IReadOnlyList<Guid> CustomerIds);
