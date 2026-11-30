namespace Kofi.Ordering.Contracts.Queries;

public record CustomerInfo(Guid Id, string Name, string Email, bool HasSavedCard, string? CardLabel);
