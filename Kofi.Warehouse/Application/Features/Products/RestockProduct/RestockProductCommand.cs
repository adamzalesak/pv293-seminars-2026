namespace Kofi.Warehouse.Application.Features.Products.RestockProduct;

public record RestockProductCommand
{
    public Guid Id { get; init; }
    public int Quantity { get; init; }
}
