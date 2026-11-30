namespace Kofi.Ordering.Contracts.Queries;

// Answered with a CustomerInfo, or null for an unknown customer.
public record GetCustomerInfo(Guid CustomerId);
