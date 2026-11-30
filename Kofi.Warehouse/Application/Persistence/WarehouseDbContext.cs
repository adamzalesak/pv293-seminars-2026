using Kofi.Common.Persistence;
using Kofi.Warehouse.Domain.Products;
using Kofi.Warehouse.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Warehouse.Application.Persistence;

public class WarehouseDbContext(DbContextOptions<WarehouseDbContext> options) : AggregateDbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockReservation> Reservations => Set<StockReservation>();

    // The mappings live in Infrastructure; the context only picks them up.
    protected override void ConfigureModel(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WarehouseDbContext).Assembly);
}
