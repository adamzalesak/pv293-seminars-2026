using System.Reflection;
using Kofi.Common.Bootstrap;
using Kofi.Warehouse.API.Endpoints;
using Kofi.Warehouse.Application.Persistence;
using Kofi.Warehouse.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kofi.Warehouse;

public static class ModuleRegistration
{
    public static IServiceCollection AddWarehouseModule(this IServiceCollection services,
        string connectionString, ICollection<Assembly> moduleAssemblies)
    {
        moduleAssemblies.Add(typeof(ModuleRegistration).Assembly);

        services.AddDbContext<WarehouseDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IModuleInitializer, ModuleInitializer>();

        return services;
    }

    public static WebApplication MapWarehouseModule(this WebApplication app)
    {
        app.MapStockEndpoints();
        return app;
    }
}
