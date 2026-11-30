using Kofi.Warehouse.Domain.Products;
using Wolverine.Persistence.EventSourcing;

namespace Kofi.Warehouse.Application.Features.Products.ChangeShelfLocation;

public static class ChangeShelfLocationHandler
{
    public static ShelfLocationChanged Handle(ChangeShelfLocationCommand command, [WriteModel] Product product) =>
        product.MoveTo(command.ShelfLocation);
}
