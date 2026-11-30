namespace Kofi.Catalog.Models;

// A price is checked where it comes in, by the slice's validator (PriceRules).
public record Price(decimal Amount, string Currency);
