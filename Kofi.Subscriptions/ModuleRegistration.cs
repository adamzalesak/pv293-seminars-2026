using System.Reflection;
using Kofi.Common.Bootstrap;
using Kofi.Subscriptions.API.Endpoints;
using Kofi.Subscriptions.Application.Features.Subscriptions.ProcessDueDeliveries;
using Kofi.Subscriptions.Application.Middleware;
using Kofi.Subscriptions.Application.Persistence;
using Kofi.Subscriptions.Application.Services;
using Kofi.Subscriptions.Domain.Subscriptions;
using Kofi.Subscriptions.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace Kofi.Subscriptions;

public static class ModuleRegistration
{
    public static IServiceCollection AddSubscriptionsModule(this IServiceCollection services,
        string connectionString, ICollection<Assembly> moduleAssemblies)
    {
        moduleAssemblies.Add(typeof(ModuleRegistration).Assembly);

        services.AddDbContext<SubscriptionsDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<DueDeliveryProcessor>();
        services.AddScoped<IDeliveryProducts, DeliveryProducts>();

        // Ownership is checked once the subscription is loaded, for every handler that takes one.
        services.ConfigureWolverine(opts => opts.Policies.AddMiddleware(typeof(SubscriptionOwnershipMiddleware),
            chain => chain.Handlers.Any(h => h.Method.GetParameters().Any(p => p.ParameterType == typeof(Subscription)))));
        services.AddScoped<IModuleInitializer, ModuleInitializer>();

        return services;
    }

    public static WebApplication MapSubscriptionsModule(this WebApplication app)
    {
        app.MapSubscriptionEndpoints();
        return app;
    }
}
