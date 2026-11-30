using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.Features.Customers.RegisterCustomer;

public static class RegisterCustomerHandler
{
    public static async Task<RegisterCustomerResponse> Handle(RegisterCustomerCommand command, OrderingDbContext db,
        CancellationToken ct)
    {
        var email = new Email(command.Email);
        if (await db.Customers.AnyAsync(c => c.Email.Value == email.Value, ct))
        {
            throw new DomainRuleException("A customer with this e-mail already exists");
        }

        var customer = Customer.Register(Guid.NewGuid(), command.Name, email,
            new ShippingAddress(command.Street, command.City, command.Zip), DateTime.Now);
        db.Customers.Add(customer);

        return new RegisterCustomerResponse { Id = customer.Id, Email = customer.Email.Value };
    }
}
