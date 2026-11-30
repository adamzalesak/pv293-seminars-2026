namespace Kofi.Warehouse.Contracts.Queries;

// A product Warehouse does not know has none.
public record AvailableStock(IReadOnlyDictionary<Guid, int> Quantities)
{
    public int Of(Guid productId) => Quantities.GetValueOrDefault(productId);
}
