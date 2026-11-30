using System.Reflection;
using Kofi.Common.Bootstrap;
using Kofi.Marketing.API.Endpoints;
using Kofi.Marketing.Application.Persistence;
using Kofi.Marketing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kofi.Marketing;

public static class ModuleRegistration
{
    public static IServiceCollection AddMarketingModule(this IServiceCollection services,
        string connectionString, ICollection<Assembly> moduleAssemblies)
    {
        moduleAssemblies.Add(typeof(ModuleRegistration).Assembly);

        services.AddDbContext<MarketingDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IModuleInitializer, ModuleInitializer>();

        return services;
    }

    public static WebApplication MapMarketingModule(this WebApplication app)
    {
        app.MapCouponEndpoints();
        return app;
    }
}
