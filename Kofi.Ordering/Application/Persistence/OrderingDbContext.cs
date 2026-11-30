using Kofi.Common.Persistence;
using Kofi.Ordering.Application.Sagas;
using Kofi.Ordering.Domain.Customers;
using Kofi.Ordering.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Ordering.Application.Persistence;

public class OrderingDbContext(DbContextOptions<OrderingDbContext> options) : AggregateDbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SubscriptionOrderSaga> SubscriptionOrders => Set<SubscriptionOrderSaga>();

    // The mappings live in Infrastructure; the context only picks them up.
    protected override void ConfigureModel(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderingDbContext).Assembly);
}
