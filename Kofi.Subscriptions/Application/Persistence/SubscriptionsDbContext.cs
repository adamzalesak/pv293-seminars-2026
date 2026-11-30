using Kofi.Common.Persistence;
using Kofi.Subscriptions.Domain.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Subscriptions.Application.Persistence;

public class SubscriptionsDbContext(DbContextOptions<SubscriptionsDbContext> options) : AggregateDbContext(options)
{
    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    // The mappings live in Infrastructure; the context only picks them up.
    protected override void ConfigureModel(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SubscriptionsDbContext).Assembly);
}
