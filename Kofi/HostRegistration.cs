using System.Globalization;
using System.Reflection;
using FluentValidation;
using JasperFx.CodeGeneration;
using JasperFx.Core;
using Kofi.Auth;
using Kofi.Catalog.Contracts.Events;
using Kofi.Common.Middleware;
using Kofi.Common.Bootstrap;
using Kofi.Common.Abstractions;
using Kofi.Common.Demo;
using Kofi.Common.Domain;
using Kofi.Common.Services;
using Kofi.Host;

using Kofi.Services;
using Kofi.Subscriptions.Application.Features.Subscriptions.ProcessDueDeliveries;
using Kofi.Subscriptions.Contracts.Events;
using Kofi.Subscriptions.Domain.Subscriptions;
using Kofi.Warehouse.Contracts.Commands;
using Kofi.Warehouse.Contracts.Events;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.ErrorHandling;
using Wolverine.FluentValidation;
using Wolverine.Http;
using Wolverine.Http.FluentValidation;
using Wolverine.Persistence;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

namespace Kofi;

public static class HostRegistration
{
    public static WebApplicationBuilder AddKofiHost(this WebApplicationBuilder builder)
    {
        builder.AddServiceDefaults();
        var services = builder.Services;

        services.Configure<DemoOptions>(builder.Configuration.GetSection("Demo"));

        services.AddScoped<IEmailTransport, EmailTransport>();
        services.AddScoped<IAuditService, AuditService>();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();

        services.AddHttpClient<IPaymentGatewayClient, PaymentGatewayClient>(c => c.BaseAddress = new Uri("https+http://payments"));
        services.AddSingleton<IPaymentWebhookVerifier, PaymentWebhookVerifier>();

        services.AddProblemDetails();
        services.AddExceptionHandler<ProblemDetailsExceptionHandler>();
        services.AddOpenApi(options => options.AddBearerScheme());

        builder.AddKofiAuth();

        return builder;
    }

    public static WebApplicationBuilder AddKofiMessaging(this WebApplicationBuilder builder, string connectionString,
        IEnumerable<Assembly> assemblies)
    {
        // Wolverine's spans and metrics in the Aspire dashboard: a message
        // handled after the commit stays in the trace of the request that sent it.
        builder.Services.AddOpenTelemetry()
            .WithTracing(tracing => tracing.AddSource("Wolverine").AddSource("Npgsql"))
            .WithMetrics(metrics => metrics.AddMeter("Wolverine*"));

        ValidatorOptions.Global.LanguageManager.Culture = CultureInfo.InvariantCulture;
        builder.Services.AddWolverineHttp();

        builder.Host.UseWolverine(opts =>
        {
            // Wolverine 7 runs every handler of an event on its own: its own
            // queue and transaction, so one failing reaction does not stop the others.
            // The code around the handlers is generated when the app starts;
            // `codegen write` only writes it out to read.
            opts.CodeGeneration.TypeLoadMode = TypeLoadMode.Dynamic;

            // The facts about one subscription or one product are handled in
            // the order they happened, by every handler of them: one
            // subscription, one lane. A saga's messages are grouped by its id.
            opts.MessagePartitioning
                .UseInferredMessageGrouping()
                .ByPropertyNamed(nameof(SubscriptionActivated.SubscriptionId), nameof(ProductChangedIntegrationEvent.ProductId))
                .PublishToPartitionedLocalMessaging("subscriptions", 4, topology =>
                {
                    topology.Message(typeof(SubscriptionActivated));
                    topology.Message(typeof(SubscriptionProductChanged));
                    topology.Message(typeof(SubscriptionCancelled));
                    topology.Message(typeof(SubscriptionActivatedIntegrationEvent));
                    topology.Message(typeof(SubscriptionProductChangedIntegrationEvent));
                    topology.Message(typeof(SubscriptionCancelledIntegrationEvent));
                });
            opts.MessagePartitioning.PublishToPartitionedLocalMessaging("products", 4, topology =>
            {
                topology.Message(typeof(ProductChangedIntegrationEvent));
                topology.Message(typeof(StockLevelChangedIntegrationEvent));
            });

            // Handlers are found by Wolverine's convention: a name ending in
            // Handler, a saga, an HTTP endpoint.
            foreach (var assembly in assemblies)
            {
                opts.Discovery.IncludeAssembly(assembly);
            }

            // The messages themselves are kept in the wolverine schema; EF
            // handlers write their outbox rows there too. Until the warehouse
            // moved out, its Marten kept them.
            opts.PersistMessagesWithPostgresql(connectionString, "wolverine");
            // Every handler that touches a module's DbContext runs in its own
            // transaction, together with the messages it sends.
            opts.UseEntityFrameworkCoreTransactions();
            opts.Policies.AutoApplyTransactions();
            opts.UseFluentValidation();
            // [Entity] that finds nothing ends the request with a 404.
            opts.EntityDefaults.OnMissing = OnMissing.ThrowException;
            opts.Policies.AddMiddleware(typeof(AuditMiddleware), chain => chain.MessageType.Name.EndsWith("Command"));
            // Domain events raised inside a Wolverine handler leave with its transaction.
            opts.PublishDomainEventsFromEntityFrameworkCore<AggregateRoot>(a => a.DomainEvents);
            // A typed HTTP client is built by a factory the generated code cannot inline.
            opts.CodeGeneration.AlwaysUseServiceLocationFor<IPaymentGatewayClient>();

            // The warehouse runs elsewhere (ADR-0016): what it is asked or told
            // goes to its queue in RabbitMQ, and its events come to ours. The
            // handlers and the code that sends do not change: InvokeAsync
            // waits for the reply from the warehouse instead of a local handler.
            opts.UseRabbitMq(new Uri(builder.Configuration.GetConnectionString("rabbit") ?? "amqp://localhost"))
                .AutoProvision()
                .BindExchange("warehouse-events").ToQueue("shop");
            opts.Publish(rule =>
            {
                rule.MessagesFromAssembly(typeof(ReserveStock).Assembly);
                rule.Message<ProductCreatedIntegrationEvent>();
                rule.ToRabbitQueue("warehouse");
            });
            // Wolverine hands each event from this queue to every handler of it.
            opts.ListenToRabbitQueue("shop");
            // A message to the warehouse is stored with the change that sends it
            // and leaves after the commit, even if the broker is away for a while.
            opts.Policies.UseDurableOutboxOnAllSendingEndpoints();
            opts.Policies.UseDurableInboxOnAllListeners();

            // A message waits in the database until its handler is done, so a
            // crash does not lose it.
            opts.Policies.UseDurableLocalQueues();
            // One node: after a restart it takes over its stored messages at once.
            opts.Durability.Mode = DurabilityMode.Solo;
            // Storage for [Deduplicated]: ids a handler has already seen.
            opts.Durability.MessageDeduplicationMode = MessageDeduplicationMode.CompareByString;

            // Every day, instead of a cron job in our infrastructure.
            opts.Schedules.ScheduleRecurring<PrepareDueDeliveries>(
                builder.Configuration["Subscriptions:DueDeliveriesCron"] ?? "0 6 * * *");

            // The first rule that matches decides. A rule of the domain, or data
            // that is not there, says the same next time: the message goes
            // straight to the dead letter queue, a request gets its answer.
            opts.OnException<DomainRuleException>()
                .Or<NotFoundException>()
                .Or<RequiredDataMissingException>()
                .Or<ValidationException>()
                .MoveToErrorQueue();
            // Someone else saved the same data first: run again at once, with
            // the data read afresh. This holds for InvokeAsync too.
            opts.OnException<DbUpdateConcurrencyException>()
                .RetryWithCooldown(50.Milliseconds(), 100.Milliseconds(), 250.Milliseconds());
            // Anything else, an outage for instance, is tried again later, each
            // time waiting twice as long; after the last try the message waits
            // in the dead letter queue for a person. A request does not wait:
            // InvokeAsync gets the exception at once. Production would wait
            // minutes, not seconds.
            opts.OnAnyException()
                .ScheduleRetry(1.Seconds(), 2.Seconds(), 4.Seconds())
                .Then.MoveToErrorQueue();
        });

        return builder;
    }

    public static WebApplication UseKofiHost(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStaticFiles();
        app.MapDefaultEndpoints();
        app.MapOpenApi();
        app.MapScalarApiReference();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapAuthEndpoints();
        app.MapWolverineEndpoints(opts => opts.UseFluentValidationProblemDetailMiddleware());

        return app;
    }

    public static async Task InitializeModulesAsync(this WebApplication app, CancellationToken ct = default)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var initializers = services.GetServices<IModuleInitializer>().ToList();

        foreach (var initializer in initializers)
        {
            await initializer.InitializeSchema(ct);
        }

        foreach (var initializer in initializers)
        {
            await initializer.Seed(ct);
        }
    }
}
