using Kofi.Catalog.Features;
using Kofi.Catalog.Models;
using Xunit;

namespace Kofi.Catalog.Tests.Features;

public class CreateProductTests
{
    [Fact]
    public void A_new_product_is_a_draft_to_insert_and_a_fact_to_publish()
    {
        var (created, insert, published, snapshot) = CreateProductEndpoint.Handle(
            new CreateProductRequest { Name = "Kenya AA", Description = "", Price = 14.20m });

        var product = insert.Entity;
        Assert.Equal(ProductStatus.Draft, product.Status);
        Assert.Equal(new Price(14.20m, "EUR"), product.Price);
        Assert.Equal(product.Id, created.Value!.Id);
        Assert.Equal(product.Id, published.ProductId);
        Assert.Equal((product.Id, 1), (snapshot.ProductId, snapshot.Version));
    }
}
