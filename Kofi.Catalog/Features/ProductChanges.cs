using Kofi.Catalog.Contracts.Events;

namespace Kofi.Catalog.Features;

public static class ProductChanges
{
    // Every slice that changes a product announces its new state this way.
    public static ProductChangedIntegrationEvent Changed(this Product product)
    {
        product.Version++;
        return product.Snapshot();
    }

    public static ProductChangedIntegrationEvent Snapshot(this Product product) =>
        new(product.Id, product.Name, product.Description, product.Price.Amount, product.Price.Currency,
            product.Status.ToString(),
            CanBeSold: product.Status is ProductStatus.Active or ProductStatus.Discontinued,
            CanBeSubscribed: product.Status is ProductStatus.Active,
            product.Origin, product.RoastedOn, product.ImageUrl, product.ActiveSubscriptionCount, product.Version);
}
