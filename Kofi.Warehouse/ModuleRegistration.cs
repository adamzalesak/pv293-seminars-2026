using System.Reflection;
using Kofi.Common.Bootstrap;
using Kofi.Warehouse.API.Endpoints;
using Kofi.Warehouse.Infrastructure.Persistence;
using JasperFx.Events.Projections;
using Kofi.Warehouse.Application.Projections;
using Kofi.Warehouse.Domain.Products;
using Marten;
using Marten.Newtonsoft;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Weasel.Core;
using Wolverine.Marten;

namespace Kofi.Warehouse;

public static class ModuleRegistration
{
    public static IServiceCollection AddWarehouseModule(this IServiceCollection services, string connectionString, ICollection<Assembly> moduleAssemblies)
    {
        moduleAssemblies.Add(typeof(ModuleRegistration).Assembly);

        // Warehouse keeps its stream of movements and its reservations in
        // Marten, in its own schema of the same PostgreSQL (ADR-0014). Marten
        // also keeps Wolverine's messages for the whole application.
        services.AddMarten(options =>
            {
                options.Connection(connectionString);
                options.DatabaseSchemaName = "warehouse";
                // Documents are built through their private constructors and
                // setters, as EF did, so the domain needs no JSON attributes.
                // Plain JSON, without .NET type names: no document or event of
                // ours is polymorphic.
                options.UseNewtonsoftForSerialization(
                    nonPublicMembersStorage: NonPublicMembersStorage.All,
                    configure: json => json.TypeNameHandling = TypeNameHandling.None);
                // The current stock of every product, saved with its events.
                options.Projections.Snapshot<Product>(SnapshotLifecycle.Inline);
                // When and for how long each product was sold out, saved with its events too.
                options.Projections.Snapshot<StockOutHistory>(SnapshotLifecycle.Inline);
            })
            .UseLightweightSessions()
            .IntegrateWithWolverine(wolverine => wolverine.MessageStorageSchemaName = "wolverine");

        services.AddScoped<IModuleInitializer, ModuleInitializer>();

        return services;
    }

    public static WebApplication MapWarehouseModule(this WebApplication app)
    {
        app.MapStockEndpoints();
        return app;
    }
}
