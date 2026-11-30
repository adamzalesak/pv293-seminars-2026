namespace Kofi.Marketing.Contracts.Queries;

// Marketing decides who may use a code; the caller only learns the discount.
// Answered with a CouponDiscount, or a DomainRuleException when the code cannot be used.
public record ValidateCoupon(string Code, Guid CustomerId);
