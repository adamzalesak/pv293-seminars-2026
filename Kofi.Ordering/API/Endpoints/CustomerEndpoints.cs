using Kofi.Ordering.Application.Features.Customers.GetCustomer;
using Kofi.Ordering.Application.Features.Customers.GetCustomers;
using Kofi.Ordering.Application.Features.Customers.MakeCustomerVip;
using Kofi.Ordering.Application.Features.Customers.RegisterCustomer;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine;

namespace Kofi.Ordering.API.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this WebApplication app)
    {
        var customers = app.MapGroup("/customers").WithTags("Customers").RequireAuthorization(Roles.Administrator);

        customers.MapGet("", async Task<Ok<List<CustomerSummary>>> (IMessageBus bus) =>
            TypedResults.Ok(await bus.InvokeAsync<List<CustomerSummary>>(new GetCustomersQuery())));

        customers.MapGet("/{id:guid}", async Task<Results<Ok<CustomerDetail>, NotFound>> (IMessageBus bus, Guid id) =>
        {
            var customer = await bus.InvokeAsync<CustomerDetail?>(new GetCustomerQuery { Id = id });
            return customer == null ? TypedResults.NotFound() : TypedResults.Ok(customer);
        });

        customers.MapPost("", async Task<Created<RegisterCustomerResponse>> (IMessageBus bus, RegisterCustomerCommand command) =>
        {
            var customer = await bus.InvokeAsync<RegisterCustomerResponse>(command);
            return TypedResults.Created($"/customers/{customer.Id}", customer);
        });

        customers.MapPost("/{id:guid}/vip", async Task<NoContent> (IMessageBus bus, Guid id) =>
        {
            await bus.InvokeAsync(new MakeCustomerVipCommand { Id = id });
            return TypedResults.NoContent();
        });
    }
}
