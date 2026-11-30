using Kofi.Common.Persistence;
using Kofi.Marketing.Domain.Coupons;
using Microsoft.EntityFrameworkCore;

namespace Kofi.Marketing.Application.Persistence;

public class MarketingDbContext(DbContextOptions<MarketingDbContext> options) : AggregateDbContext(options)
{
    public DbSet<Coupon> Coupons => Set<Coupon>();

    // The mappings live in Infrastructure; the context only picks them up.
    protected override void ConfigureModel(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MarketingDbContext).Assembly);
}
