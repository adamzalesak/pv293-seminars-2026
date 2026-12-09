using Kofi.Catalog.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kofi.Catalog.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> product)
    {
        product.ToTable("Products", "catalog");
        product.HasKey(p => p.Id);
        product.Property(p => p.Status).HasConversion<string>();
        // Two changes at once cannot both publish the same version.
        product.Property(p => p.Version).IsConcurrencyToken();
        product.ComplexProperty(p => p.Price, price =>
        {
            price.Property(p => p.Amount).HasColumnName("Price").HasPrecision(18, 2);
            price.Property(p => p.Currency).HasColumnName("PriceCurrency");
        });
    }
}
