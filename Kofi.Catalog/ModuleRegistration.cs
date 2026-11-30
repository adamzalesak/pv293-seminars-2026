using System.Reflection;
using Kofi.Catalog.Persistence;
using Kofi.Common.Bootstrap;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kofi.Catalog;

public static class ModuleRegistration
{
    // The endpoints are Wolverine's: the host maps them with all the others.
    public static IServiceCollection AddCatalogModule(this IServiceCollection services,
        string connectionString, ICollection<Assembly> moduleAssemblies)
    {
        moduleAssemblies.Add(typeof(ModuleRegistration).Assembly);

        services.AddDbContext<CatalogDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IModuleInitializer, ModuleInitializer>();

        return services;
    }
}
