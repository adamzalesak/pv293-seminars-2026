using Kofi.Ordering.Domain.Customers;
using Wolverine.Persistence;

namespace Kofi.Ordering.Application.Features.Customers.MakeCustomerVip;

public static class MakeCustomerVipHandler
{
    public static void Handle(MakeCustomerVipCommand command, [Entity] Customer customer) => customer.MakeVip();
}
