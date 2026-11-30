using Kofi.Warehouse.Domain.Products;
using Wolverine.Persistence.EventSourcing;

namespace Kofi.Warehouse.Application.Features.Products.RestockProduct;

// Wolverine fetches the product's stream for writing, passes the folded
// product in and appends the event that comes back.
public static class RestockProductHandler
{
    public static StockReceived Handle(RestockProductCommand command, [WriteModel] Product product) =>
        product.Restock(new Quantity(command.Quantity), command.UnitCost);
}
