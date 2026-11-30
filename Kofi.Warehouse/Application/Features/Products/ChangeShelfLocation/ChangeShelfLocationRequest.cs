namespace Kofi.Warehouse.Application.Features.Products.ChangeShelfLocation;

public record ChangeShelfLocationRequest
{
    public string ShelfLocation { get; init; } = "";
}
