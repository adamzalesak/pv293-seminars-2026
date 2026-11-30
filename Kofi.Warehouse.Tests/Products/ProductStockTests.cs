using Kofi.Common.Domain;
using Kofi.Warehouse.Domain.Products;
using Kofi.Warehouse.Domain.Shared;
using Xunit;

namespace Kofi.Warehouse.Tests.Products;

public class ProductStockTests
{
    private static readonly Guid Order = Guid.NewGuid();

    private static Product Counted(int quantity) => Product.Create(new StockCounted(Guid.NewGuid(), quantity, 5m, "A-03"));

    [Fact]
    public void Reservation_cannot_make_available_stock_negative()
    {
        var product = Counted(3);
        Assert.Throws<DomainRuleException>(() => product.Reserve(Order, new Quantity(4)));

        product = product.Apply(product.Reserve(Order, new Quantity(2)));
        Assert.Equal(1, product.StockQuantity);
        product = product.Apply(product.Release(Order, new Quantity(2)));
        Assert.Equal(3, product.StockQuantity);
    }

    [Fact]
    public void A_decision_changes_nothing_until_its_event_is_applied()
    {
        var product = Counted(3);
        var received = product.Restock(new Quantity(5), 6.5m);

        Assert.Equal(new StockReceived(5, 6.5m), received);
        Assert.Equal(3, product.StockQuantity);
        Assert.Equal(8, product.Apply(received).StockQuantity);
    }
}
