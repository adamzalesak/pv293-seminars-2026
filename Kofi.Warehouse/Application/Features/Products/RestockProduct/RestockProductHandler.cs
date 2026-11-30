using Kofi.Warehouse.Domain.Products;
using Wolverine.Persistence;

namespace Kofi.Warehouse.Application.Features.Products.RestockProduct;

public static class RestockProductHandler
{
    public static void Handle(RestockProductCommand command, [Entity] Product product) =>
        product.Restock(new Quantity(command.Quantity));
}
