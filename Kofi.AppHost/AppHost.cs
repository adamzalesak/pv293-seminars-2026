var builder = DistributedApplication.CreateBuilder(args);

// No data volume: every run starts from the seeded state.
var postgres = builder.AddPostgres("postgres");

var db = postgres.AddDatabase("kofidb");

// A test inbox: every e-mail the shop sends lands here, nothing leaves the machine.
var mail = builder.AddMailPit("mail");

// Stands in for the card payment provider; not part of KoFI.
var payments = builder.AddDotnetProject("payments", "../PaymentGateway/PaymentGateway.csproj");

// The search engine for the Search module; like the database, it starts empty
// on every run, and Search fills it from Catalog.
var opensearch = builder.AddContainer("opensearch", "opensearchproject/opensearch", "3.9.0")
    .WithHttpEndpoint(targetPort: 9200, name: "http")
    .WithEnvironment("discovery.type", "single-node")
    .WithEnvironment("DISABLE_SECURITY_PLUGIN", "true")
    .WithEnvironment("DISABLE_INSTALL_DEMO_CONFIG", "true")
    .WithEnvironment("OPENSEARCH_JAVA_OPTS", "-Xms512m -Xmx512m")
    .WithHttpHealthCheck("/_cluster/health");

// The broker between the shop and the warehouse. It runs in the cloud with
// the shop; while the hall is offline, the warehouse's messages wait in its outbox.
var rabbit = builder.AddRabbitMQ("rabbit").WithManagementPlugin();

// The warehouse as a service of its own, with its own database. Locally it
// shares the PostgreSQL server; in the hall it would have its own.
var warehousedb = postgres.AddDatabase("warehousedb");
builder.AddDotnetProject("warehouse", "../Kofi.Warehouse/Kofi.Warehouse.csproj")
    .WithReference(warehousedb)
    .WithReference(rabbit)
    .WaitFor(warehousedb)
    .WaitFor(rabbit);

var api = builder.AddDotnetProject("api", "../Kofi/Kofi.csproj")
    .WithReference(db)
    .WithReference(mail)
    .WithReference(payments)
    .WithReference(rabbit)
    .WithEnvironment("ConnectionStrings__opensearch", opensearch.GetEndpoint("http"))
    .WaitFor(db)
    .WaitFor(rabbit)
    .WaitFor(opensearch);

// The provider calls the shop back after every payment decision.
payments.WithEnvironment("Webhook__Url", ReferenceExpression.Create($"{api.GetEndpoint("http")}/payments/webhook"));

// The shop's front end. Vite proxies /api to the API, so the browser sees one origin.
builder.AddViteApp("web", "../Kofi.Web")
    .WithPnpm()
    .WithEndpoint("http", e => e.Port = int.Parse(builder.Configuration["Kofi:WebPort"] ?? "5173"))
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
