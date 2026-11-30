namespace Kofi.Warehouse.Application.Features.Products.RestockProduct;

public record RestockProductRequest
{
    public int Quantity { get; init; }
    public decimal UnitCost { get; init; }
}
