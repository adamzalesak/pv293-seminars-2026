namespace Kofi.Warehouse.Application.Features.Products.ChangeShelfLocation;

public record ChangeShelfLocationCommand
{
    public Guid Id { get; init; }
    public string ShelfLocation { get; init; } = "";
}
