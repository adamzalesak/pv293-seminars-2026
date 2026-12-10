using System.Reflection;
using System.Text;
using FluentValidation;
using JasperFx;
using JasperFx.CodeGeneration;
using JasperFx.Core;
using JasperFx.Events;
using Kofi.Common.Abstractions;
using Kofi.Common.Bootstrap;
using Kofi.Warehouse;
using Kofi.Warehouse.Contracts.Events;
using Kofi.Warehouse.Host;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Scalar.AspNetCore;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.FluentValidation;
using Wolverine.Persistence;
using Wolverine.RabbitMQ;

// The warehouse runs in the hall as a service of its own (ADR-0016): its own
// process and database, and Marten keeps its messages.
var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddSource("Wolverine").AddSource("Npgsql"))
    .WithMetrics(metrics => metrics.AddMeter("Wolverine*"));

var assemblies = new List<Assembly>();
builder.Services.AddWarehouseModule(builder.Configuration.GetConnectionString("warehousedb")!, assemblies);

// The shop issues the tokens; the warehouse checks them with the same key.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = builder.Configuration["Auth:Issuer"],
            ValidAudience = builder.Configuration["Auth:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Auth:SigningKey"]!)),
            NameClaimType = "email",
            RoleClaimType = "role",
        };
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Roles.Administrator, policy => policy.RequireRole(Roles.Administrator));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<WarehouseProblems>();

builder.Host.UseWolverine(opts =>
{
    foreach (var assembly in assemblies)
    {
        opts.Discovery.IncludeAssembly(assembly);
    }

    // Everything for the warehouse arrives in its queue; its events go to an
    // exchange, whoever listens. The outbox keeps them while the broker is out
    // of reach.
    opts.UseRabbitMq(new Uri(builder.Configuration.GetConnectionString("rabbit") ?? "amqp://localhost"))
        .AutoProvision();
    opts.ListenToRabbitQueue("warehouse");
    opts.Publish(rule =>
    {
        rule.MessagesFromNamespaceContaining<StockReservedIntegrationEvent>();
        rule.ToRabbitExchange("warehouse-events");
    });
    opts.Policies.UseDurableOutboxOnAllSendingEndpoints();
    opts.Policies.UseDurableInboxOnAllListeners();

    // The code around the handlers is generated when the service starts.
    opts.CodeGeneration.TypeLoadMode = TypeLoadMode.Dynamic;
    opts.Policies.AutoApplyTransactions();
    opts.UseFluentValidation();
    // [Entity] that finds nothing ends the request with a 404, as in the shop.
    opts.EntityDefaults.OnMissing = OnMissing.ThrowException;
    opts.Policies.UseDurableLocalQueues();
    opts.Durability.Mode = DurabilityMode.Solo;

    // The same rules as in the shop: a rule of the domain or missing data
    // goes straight to the dead letter queue, a concurrent write to a
    // product's stream runs again, anything else is tried again later.
    opts.OnException<DomainRuleException>()
        .Or<NotFoundException>()
        .Or<RequiredDataMissingException>()
        .Or<ValidationException>()
        .MoveToErrorQueue();
    opts.OnException<EventStreamUnexpectedMaxEventIdException>()
        .Or<ExistingStreamIdCollisionException>()
        .Or<PostgresException>(e => e is { SqlState: PostgresErrorCodes.UniqueViolation, TableName: "mt_events" }
            or { SqlState: "MT003" })
        .RetryWithCooldown(50.Milliseconds(), 100.Milliseconds(), 250.Milliseconds());
    opts.OnAnyException()
        .ScheduleRetry(1.Seconds(), 2.Seconds(), 4.Seconds())
        .Then.MoveToErrorQueue();
});

// The warehouse describes its own endpoints and has its own reference, as
// the shop does.
builder.Services.AddOpenApi(options => options.AddBearerScheme());

var app = builder.Build();
app.UseExceptionHandler();
app.MapDefaultEndpoints();
app.UseAuthentication();
app.UseAuthorization();
app.MapWarehouseModule();
app.MapOpenApi();
app.MapScalarApiReference();

if (args.Length == 0)
{
    using var scope = app.Services.CreateScope();
    foreach (var initializer in scope.ServiceProvider.GetServices<IModuleInitializer>())
    {
        await initializer.InitializeSchema(CancellationToken.None);
        await initializer.Seed(CancellationToken.None);
    }
}

return await app.RunJasperFxCommands(args);
