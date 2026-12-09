using Kofi.Catalog.Features;
using Kofi.Catalog.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Wolverine.Http;
using Xunit;

namespace Kofi.Catalog.Tests.Features;

// The rule and the change are plain functions: no database, no mocks.
public class DiscontinueProductTests
{
    private static Product A(ProductStatus status) =>
        new() { Id = Guid.NewGuid(), Name = "Coffee", Price = new Price(12, "EUR"), Status = status };

    [Theory]
    [InlineData(ProductStatus.Draft)]
    [InlineData(ProductStatus.Inactive)]
    [InlineData(ProductStatus.Discontinued)]
    public void Only_an_active_product_can_be_discontinued(ProductStatus status)
    {
        Assert.Equal(400, DiscontinueProductEndpoint.Before(A(status)).Status);
    }

    [Fact]
    public void A_missing_product_is_not_found()
    {
        Assert.Equal(404, DiscontinueProductEndpoint.Before(null).Status);
    }

    [Fact]
    public void An_active_product_goes_on_sell_through()
    {
        var product = A(ProductStatus.Active);
        Assert.Same(WolverineContinue.NoProblems, DiscontinueProductEndpoint.Before(product));

        var (result, changed) = DiscontinueProductEndpoint.Handle(product);
        Assert.IsType<NoContent>(result);
        Assert.Equal(ProductStatus.Discontinued, product.Status);
        Assert.Equal(("Discontinued", 2), (changed.Status, changed.Version));
    }
}
