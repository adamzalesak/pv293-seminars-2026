using System.Reflection;
using Kofi.Common.Bootstrap;
using Kofi.Ordering.API.Endpoints;
using Kofi.Ordering.Application.Persistence;
using Kofi.Ordering.Application.Sagas;
using Kofi.Ordering.Application.Services;
using Kofi.Ordering.Infrastructure.Persistence;
using Kofi.Ordering.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kofi.Ordering;

public static class ModuleRegistration
{
    public static IServiceCollection AddOrderingModule(this IServiceCollection services,
        string connectionString, ICollection<Assembly> moduleAssemblies)
    {
        moduleAssemblies.Add(typeof(ModuleRegistration).Assembly);

        services.AddDbContext<OrderingDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IOrderEmailService, OrderEmailService>();
        services.AddOptions<SubscriptionOrderOptions>().BindConfiguration("Ordering");

        services.AddScoped<IModuleInitializer, ModuleInitializer>();

        return services;
    }

    public static WebApplication MapOrderingModule(this WebApplication app)
    {
        app.MapOrderEndpoints();
        app.MapCustomerEndpoints();
        app.MapPaymentCardEndpoints();
        app.MapPaymentWebhookEndpoints();

        return app;
    }
}
