using Kofi.Warehouse.Domain.Products;
using Wolverine.Persistence;

namespace Kofi.Warehouse.Application.Features.Products.ChangeShelfLocation;

public static class ChangeShelfLocationHandler
{
    public static void Handle(ChangeShelfLocationCommand command, [Entity] Product product) =>
        product.MoveTo(command.ShelfLocation);
}
