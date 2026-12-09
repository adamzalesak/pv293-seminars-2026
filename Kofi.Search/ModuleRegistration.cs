using System.Reflection;
using Kofi.Common.Bootstrap;
using Kofi.Search.Index;
using Microsoft.Extensions.DependencyInjection;

namespace Kofi.Search;

public static class ModuleRegistration
{
    // Search owns no table: its data is the OpenSearch index, filled from
    // Catalog's snapshots and Warehouse's stock levels.
    public static IServiceCollection AddSearchModule(this IServiceCollection services,
        string openSearchUrl, ICollection<Assembly> moduleAssemblies)
    {
        moduleAssemblies.Add(typeof(ModuleRegistration).Assembly);

        services.AddHttpClient(nameof(ProductIndex), http => http.BaseAddress = new Uri(openSearchUrl));
        services.AddSingleton<ProductIndex>();
        services.AddScoped<IModuleInitializer, ModuleInitializer>();
        services.AddHostedService<Backfill>();

        return services;
    }
}
