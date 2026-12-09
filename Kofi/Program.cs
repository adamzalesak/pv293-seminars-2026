using JasperFx;
using System.Reflection;
using Kofi;
using Kofi.Catalog;
using Kofi.Marketing;
using Kofi.Ordering;
using Kofi.Search;
using Kofi.Subscriptions;
using Kofi.Warehouse;

var builder = WebApplication.CreateBuilder(args);
builder.AddKofiHost();
var kofidb = builder.Configuration.GetConnectionString("kofidb")!;
var moduleAssemblies = new List<Assembly>();
builder.Services.AddWarehouseModule(kofidb, moduleAssemblies);
builder.Services.AddOrderingModule(kofidb, moduleAssemblies);
builder.Services.AddSubscriptionsModule(kofidb, moduleAssemblies);
builder.Services.AddMarketingModule(kofidb, moduleAssemblies);
// Catalog comes last: it loads its copy of the subscriptions after they are seeded.
builder.Services.AddCatalogModule(kofidb, moduleAssemblies);
// Without Aspire (codegen, tests) nothing listens there; the index is only reached at runtime.
builder.Services.AddSearchModule(builder.Configuration.GetConnectionString("opensearch") ?? "http://localhost:9200",
    moduleAssemblies);
builder.AddKofiMessaging(moduleAssemblies);

var app = builder.Build();
app.UseKofiHost();
app.MapWarehouseModule();
app.MapOrderingModule();
app.MapSubscriptionsModule();
app.MapMarketingModule();
// `dotnet run -- codegen write` writes the code Wolverine generates for every
// handler into Internal/Generated; without arguments the API starts.
if (args.Length == 0)
{
    await app.InitializeModulesAsync();
}

return await app.RunJasperFxCommands(args);
