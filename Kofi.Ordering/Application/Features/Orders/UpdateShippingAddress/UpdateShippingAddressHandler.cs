using Kofi.Ordering.Domain.Orders;
using Kofi.Ordering.Domain.Shared;
using Wolverine.Persistence;

namespace Kofi.Ordering.Application.Features.Orders.UpdateShippingAddress;

public static class UpdateShippingAddressHandler
{
    public static void Handle(UpdateShippingAddressCommand command, [Entity] Order order) =>
        order.ChangeAddress(new ShippingAddress(command.Street, command.City, command.Zip));
}
