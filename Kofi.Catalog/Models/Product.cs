namespace Kofi.Catalog.Models;

// What the catalogue keeps about a product. It is plain data: the rules for
// changing it live in the slice that changes it.
public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public Price Price { get; set; } = null!;
    public ProductStatus Status { get; set; }
    public string? ImageUrl { get; set; }
    public DateOnly? RoastedOn { get; set; }
    public string? Origin { get; set; }

    // Running subscriptions for the product, counted from the copy of the
    // subscriptions, so that the snapshot can carry it.
    public int ActiveSubscriptionCount { get; set; }

    // Grows with every change; the snapshot Catalog publishes carries it.
    public int Version { get; set; } = 1;
}
