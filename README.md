# KoFI

KoFI has two deployables (ADR-0016): the shop in the cloud (`Kofi`) and the
warehouse in the hall (`Kofi.Warehouse`), joined by RabbitMQ. Catalog,
Ordering, Subscriptions and Marketing own their models and database schemas
in the shop; Search keeps an OpenSearch index built from Catalog and
Warehouse; the warehouse has its own database. A module
references another module's Contracts assembly, never its implementation.
Contracts contain plain records only, in three folders: `Queries/` (what the
module answers, with the answer), `Commands/` (what it can be asked to do)
and `Events/` (what it publishes). Common contains technical
abstractions.

Ordering owns Customer, the saved card reference, the delivery address and
orders. The customer authorises a card in Ordering (`/payment-card`); every
subscription delivery is charged to it. Order lines and addresses remain
historical snapshots. Catalog and Warehouse have different local Product
models correlated by ProductId. Only Warehouse has StockQuantity and
ShelfLocation. Stock means available quantity; reservation subtracts, release
adds, shipping does not subtract again. A new product starts with an empty
stock, created by Warehouse when Catalog publishes
`ProductCreatedIntegrationEvent`; goods arrive by `/products/{id}/restock`
with the purchase price of a unit.

Warehouse is event sourced (ADR-0014). Every product has a stream of
movements in Marten, in the warehouse's own database (`mt_events`, `mt_streams`): it
starts with `StockCounted` and goes on with `StockReceived`, `StockReserved`,
`StockReleased` and `ShelfLocationChanged`. The product is folded from its
events: a decision returns an event, `Apply` returns the next state. The
current stock is an inline snapshot (`mt_doc_product`), saved with the
events and rebuilt from them on startup; `GET /warehouse/stock` and
`GET /warehouse/products/{id}/stock` read it. Reservations are Marten documents
(`mt_doc_stockreservation`). `GET /warehouse/valuation?at=` values the
stock at a weighted average purchase price at any moment since the stream
began; `GET /warehouse/products/{id}/stock-outs` tells when and for how long
a product was sold out. Both fold the events when asked. Marten also keeps
the warehouse's Wolverine messages; the shop keeps its own in PostgreSQL,
schema `wolverine`.

Every command, query and event is a Wolverine handler (ADR-0011). Each handler
runs in its own transaction against its own module's DbContext, together with
the messages it sends (ADR-0013). A handler asks another module by a query
message (`InvokeAsync`, e.g. `GetProductInfo`), which runs in that module's
own transaction, and changes it only by a command message. A web order is saved as
`Pending` and announces `OrderPlaced`; Ordering then asks Warehouse to
reserve its goods (`ReserveStock`) and the answer confirms the order (`New`,
confirmation e-mail) or rejects it (`Rejected`). Only an order that is `New`
can be paid. The administrator's added item is reserved at once, with
`InvokeAsync(ReserveStock)` in Warehouse's own transaction (over RabbitMQ,
see below); a cancelled order
or a removed item sends `ReturnStock`. External card charges and e-mails are
outside any rollback.

Marketing owns coupons. The administrator issues, edits and invalidates
them; activating a subscription gives the customer a referral code to pass on
(15 %, 90 days). A customer types a code when placing an order: Ordering asks
`ValidateCoupon` and keeps the code and the discount on the order.
The discount applies to the items, not to shipping. Each customer uses a
coupon once, and the owner of a referral code cannot use it.

Modules announce what happened through integration events in their
Contracts. Every event, domain or integration, is stored by Wolverine in the
handler's transaction and handed to its handlers after the commit. Each handler runs on its own durable local
queue in its own transaction, so a crash or restart does not lose a message.
A failing handler is retried after 1, 2 and 4 seconds; then the message moves
to the dead letter queue (`wolverine.wolverine_dead_letters`).

Due deliveries are prepared by a Wolverine recurring message,
`PrepareDueDeliveries`, on the cron schedule in
`Subscriptions:DueDeliveriesCron` (daily at 6:00; every minute in
Development). `POST /subscriptions/process-due` runs the same by hand.

A due delivery becomes `Processing` and Subscriptions publishes
`DeliveryDueIntegrationEvent`. `SubscriptionOrderSaga` in Ordering, keyed by
the delivery id, reserves the stock in Warehouse (`ReserveStock`), places the
order and charges the saved card; the result comes by webhook. A declined
card is retried after `Ordering:PaymentRetryAfter` (a day), three tries in
all, and the customer is asked to update it. After the third decline the saga
cancels the order and releases the stock (`ReleaseStock`). Subscriptions
reacts to `OrderPaidIntegrationEvent` (delivery `Ready`) and to
`OrderFailedIntegrationEvent` or `OrderCancelledIntegrationEvent` (delivery
`Skipped`, e-mail); either way the next delivery is planned. Web checkout
does not use the saga.
Marketing issues the referral code on `SubscriptionActivatedIntegrationEvent`
and records a coupon use on `OrderPaidIntegrationEvent`. Catalog keeps its own
copy of running subscriptions per product and shows `ActiveSubscriptionCount`.

The payment provider calls `POST /payments/webhook` after every decision
about a payment, signed with HMAC-SHA256 (`X-Signature`) and retried until
it gets a 2xx answer. The shop stores it as `PaymentResultReceived` in a
durable queue before answering; its handler runs once per provider
`eventId` (`[Deduplicated]`). The webhook is the source of truth for the
payment; the customer's redirect back to the shop only shows the result
sooner. Both confirm the payment idempotently, by the order's state.

Handlers tolerate a message delivered twice: Marketing issues one referral
code per subscription and records a coupon use once per order, without
refusing it. Subscription events carry the subscription's state and version,
and Catalog's copy keeps the newest one, so events arriving out of order
cannot roll it back.

The `Demo` section in `Kofi/appsettings.json` slows down the referral coupon
handler (`MarketingDelayMs`) and makes the popularity handler in Catalog fail
(`PopularityFails`). Both are off by default.

New catalog products start Draft. `/activate` makes them Active,
`/discontinue` allows sell-through and existing deliveries but no new
subscriptions, and `/deactivate` makes them Inactive. ProductInfo exposes
consumer questions rather than the private status enum. ShippingAddress
accepts five digits with or without one space and stores e.g. 60200.

Startup creates module tables on a fresh database; contexts own their local
mapping and schema.

Wolverine generates the code of every handler at startup. To read it, write
it to `Kofi/Internal/Generated`. The generator needs a connection string,
not a running database:

```sh
ConnectionStrings__kofidb="Host=localhost" dotnet run --project Kofi -- codegen write
```

In PowerShell: `$env:ConnectionStrings__kofidb="Host=localhost"; dotnet run --project Kofi -- codegen write`.

```sh
dotnet test Kofi.slnx
```

## Run locally

Install .NET 10 SDK, Docker and Node.js/pnpm, then run:

```sh
dotnet run --project Kofi.AppHost
```

Aspire 17 runs the app through the Aspire CLI. The first build fetches the
matching CLI with `dnx`, which comes with the .NET 10 SDK. If `dnx` is not on
your PATH (the .NET SDK from Homebrew), add the SDK directory to PATH, e.g.
`export PATH="$(brew --prefix dotnet)/libexec:$PATH"`, or install the CLI
from https://get.aspire.dev.

Aspire starts PostgreSQL, OpenSearch (about half a gigabyte of memory),
RabbitMQ, the warehouse service, the external payment-provider stand-in,
MailPit, the API and the web client. Local development uses HTTP. The provider is
not part of KoFI. Without SMTP configuration, e-mails are logged.

| Role | Email | Password |
|---|---|---|
| Customer | petra@example.com | Customer123! |
| Administrator | admin@kofi.test | Admin123! |

The customer identity comes from the token. Use `Kofi/kofi.http` for
HTTP requests. The saved card is a provider token, never card details.

PostgreSQL timestamps use local time. Seed data uses fixed product/customer
IDs and dates relative to startup; restarting preserves existing data.

### Code generated by Wolverine

Wolverine generates the code around every handler and HTTP endpoint when
the app starts: loading, transaction, outbox and commit. To write it to
`Kofi/Internal/Generated` (ignored by Git), run from the repository root:

```sh
ConnectionStrings__kofidb="Host=localhost" dotnet run --project Kofi -- codegen write
```

In PowerShell:

```powershell
$env:ConnectionStrings__kofidb="Host=localhost"; dotnet run --project Kofi -- codegen write
```

The connection string only has to be set; the command does not connect to
the database.

## Module structure

Warehouse, Ordering, Subscriptions and Marketing have API (HTTP adapters),
Application (use cases, the module's DbContext), Domain (model and rules) and
Infrastructure (EF mappings, seed data and I/O) folders. A handler is a static
class whose method takes what it needs; `[Entity]` loads an aggregate by id
(a missing one answers 404) and `db.Add` stores a new one. Warehouse has no
DbContext: its handlers take a Marten `IDocumentSession`, and `[WriteModel]`
passes in the product folded from its stream and appends the event the
handler returns.

Catalog is a CRUD module cut into vertical slices: one file per use case in
`Features/` holds the request, its validator and the Wolverine HTTP endpoint.
The rules live in the slice (`Load`, `Before`, a pure `Handle`), not in an
aggregate: a product is plain data. Slices use CatalogDbContext directly,
store a new product with `Storage.Insert` and are unit-tested without a
database.

Search has no table and no domain: it keeps a products index in OpenSearch
and answers the product listing itself (`GET /search/products`). The index
is fed by the snapshot Catalog publishes after every change
(`ProductChangedIntegrationEvent`, the whole product with a version) and by
the stock Warehouse publishes after every movement
(`StockLevelChangedIntegrationEvent`, with the version of the product's
stream). Both go into one document; each part accepts only a higher version
of its own, so a late message does not overwrite a newer one. Aspire starts
OpenSearch empty; once the API runs, Search asks Catalog and Warehouse to
send everything again (`RepublishProducts`, `RepublishStockLevels`). The
product detail stays with Catalog and asks Warehouse for the stock.

The separate Contracts assembly contains only the public queries, commands
and events, as records.
Kofi remains the composition root.

## Warehouse service

`Kofi.Warehouse` runs as its own process with its own database
(`warehousedb`) and keeps its endpoints (stock, restock, shelf location, valuation,
stock-outs); it checks the shop's tokens with the same signing key. Everything
the shop sends the warehouse (its commands and queries, and
`ProductCreatedIntegrationEvent`) goes to the `warehouse` queue in RabbitMQ;
the warehouse publishes its events to the `warehouse-events` exchange, bound
to the shop's `shop` queue, and Wolverine hands each event to every handler of
it. The outbox on both sides
keeps messages while the broker or the other side is away.

The handlers and the code that sends did not change: `InvokeAsync` to the
warehouse waits for the reply over RabbitMQ (ADR-0017). It waits one second;
the question expires with it. Without an answer the product detail
returns `stockQuantity: null` (unknown, not sold out) and adding an item to
an order answers 503; the listing comes from the search index and shows the
stock the warehouse last announced. A web order is saved either way and is
confirmed once the warehouse is back.

## Tests and solution folders

Each module has its own Kofi.<Module>.Tests project next to its implementation
and Kofi.<Module>.Contracts assembly in a solution folder. Unit and architecture
tests belong to that module; there is no shared Kofi.Tests project.

ArchUnitNET checks that modules do not depend on foreign implementations,
and Contracts do not expose module implementation or the technical kernel.
Rules select exact assemblies. Test projects reference the Kofi composition
root only to load all production assemblies for these checks.

Each layered module also checks its internal dependencies: Domain cannot
depend on Application, Infrastructure, API, EF Core or ASP.NET; Application
cannot depend on Infrastructure or API; Infrastructure cannot depend on API.
The DbContext and EF Core queries in Application are intentionally allowed.
In Catalog the product data is kept apart from the slices, and no slice depends on another.

## Host and module registration

The executable web host is Kofi; Kofi.AppHost orchestrates the local Aspire
application. The default web port is 5173; `Kofi__WebPort` overrides it for
verification without stopping another running frontend.

Each module exposes Add<Module>Module (and Map<Module>Module for minimal API
endpoints) from its root ModuleRegistration.cs. Registration contributes its
assembly to Wolverine's handler discovery and registers its validators,
services and context. The host configures Wolverine once: transactions,
FluentValidation, and the audit middleware for messages named `*Command`.
Subscriptions adds the ownership middleware for every handler that takes a
Subscription. Modules initialize and seed their own tables via
IModuleInitializer; the host invokes these participants without knowing the
concrete contexts or seeders.

Product HTTP responses distinguish lifecycle status, sale eligibility and
new-subscription eligibility. The frontend supports sell-through, filters
subscription choices and validates the ShippingAddress input rules.

Host-level technical coordination lives in Kofi/Host under namespace Kofi.Host.

## Seminar 9 patches

The three seminar steps are in `patches/`. In the `seminar-9` start
checkout, apply them in order from the repository root. Run the commands
one at a time during the exercise so you can inspect each change. These
`git apply` commands work in Git Bash, PowerShell and Command Prompt.

```text
git apply patches/01-warehouse-deploys-alone.patch
git apply patches/02-rabbitmq.patch
git apply patches/03-warehouse-unreachable.patch
```

Each patch builds on the previous one. To inspect the current changes after
any step, run `git diff --stat`. The commands do not create commits. The
`seminar-9-solution` state already contains the result, so apply the
patches only to `seminar-9`.
