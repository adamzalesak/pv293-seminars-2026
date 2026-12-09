using JasperFx.Events;
using Kofi.Warehouse.Domain.Products;
using Wolverine;
using Wolverine.Persistence.EventSourcing;

namespace Kofi.Warehouse.Application.Features.Products.RestockProduct;

// Wolverine fetches the product's stream for writing; the handler appends
// the event and announces the new level.
public static class RestockProductHandler
{
    public static OutgoingMessages Handle(RestockProductCommand command, [WriteModel] IEventStream<Product> stream) =>
        [stream.Append(stream.Aggregate.Restock(new Quantity(command.Quantity), command.UnitCost))];
}
