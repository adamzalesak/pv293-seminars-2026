using Kofi.Catalog.Models;
using Kofi.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Catalog.Persistence;

public class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : AggregateDbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSubscription> ProductSubscriptions => Set<ProductSubscription>();

    protected override void ConfigureModel(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);
}
