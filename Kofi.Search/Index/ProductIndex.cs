using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Kofi.Catalog.Contracts.Events;
using Kofi.Search.Features;
using Kofi.Warehouse.Contracts.Events;

namespace Kofi.Search.Index;

// The products index in OpenSearch: a copy of the catalogue and the stock
// shaped for finding things, not a place where anything is decided. The
// requests are OpenSearch's own JSON, as its documentation writes them.
public class ProductIndex(IHttpClientFactory clients)
{
    private const string Index = "products";
    public const string ProductVersion = "productVersion";
    public const string StockVersion = "stockVersion";

    // A missing bound or origin is left out of a query rather than sent as null.
    private static readonly JsonSerializerOptions Json = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
    private static readonly JsonSerializerOptions Read = new(JsonSerializerDefaults.Web);

    private HttpClient Http => clients.CreateClient(nameof(ProductIndex));

    // Words are compared without case and accents: "mleta" finds "mletá".
    // Origin is a keyword as a whole, for counting, and words, for finding.
    public async Task EnsureCreated(CancellationToken ct)
    {
        if ((await Http.SendAsync(new HttpRequestMessage(HttpMethod.Head, Index), ct)).IsSuccessStatusCode)
        {
            return;
        }

        var created = await Http.PutAsJsonAsync(Index, new
        {
            settings = new
            {
                analysis = new
                {
                    analyzer = new { folded = new { tokenizer = "standard", filter = new[] { "lowercase", "asciifolding" } } },
                    normalizer = new { folded = new { filter = new[] { "lowercase", "asciifolding" } } },
                },
            },
            mappings = new
            {
                properties = new
                {
                    name = new
                    {
                        type = "text", analyzer = "folded",
                        fields = new { sort = new { type = "keyword", normalizer = "folded" } },
                    },
                    description = new { type = "text", analyzer = "folded" },
                    origin = new { type = "keyword", fields = new { text = new { type = "text", analyzer = "folded" } } },
                    status = new { type = "keyword" },
                    canBeSold = new { type = "boolean" },
                    canBeSubscribed = new { type = "boolean" },
                    price = new { type = "double" },
                    roastedOn = new { type = "date" },
                    imageUrl = new { type = "keyword", index = false },
                    activeSubscriptionCount = new { type = "integer" },
                    available = new { type = "integer" },
                    productVersion = new { type = "long" },
                    stockVersion = new { type = "long" },
                },
            },
        }, Json, ct);
        created.EnsureSuccessStatusCode();
    }

    public async Task<long> CountWith(string field, CancellationToken ct)
    {
        var response = await Http.PostAsJsonAsync($"{Index}/_count", new { query = new { exists = new { field } } }, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonNode>(ct))!["count"]!.GetValue<long>();
    }

    // Two owners write into one document: Catalog the product, Warehouse its
    // stock. Each part keeps the version it came with and takes only a higher
    // one, so a part arriving late, or sent again by a backfill, does not
    // overwrite a newer one, and neither owner overwrites the other's part.
    // Returns false for such a stale part.
    public Task<bool> Put(ProductChangedIntegrationEvent product, CancellationToken ct) =>
        Update(product.ProductId, ProductVersion, product.Version, new Dictionary<string, object?>
        {
            ["name"] = product.Name,
            ["description"] = product.Description,
            ["origin"] = product.Origin,
            ["status"] = product.Status,
            ["canBeSold"] = product.CanBeSold,
            ["canBeSubscribed"] = product.CanBeSubscribed,
            ["price"] = product.Price,
            ["roastedOn"] = product.RoastedOn,
            ["imageUrl"] = product.ImageUrl,
            ["activeSubscriptionCount"] = product.ActiveSubscriptionCount,
        }, ct);

    public Task<bool> PutStock(StockLevelChangedIntegrationEvent stock, CancellationToken ct) =>
        Update(stock.ProductId, StockVersion, stock.Version,
            new Dictionary<string, object?> { ["available"] = stock.Available }, ct);

    private async Task<bool> Update(Guid id, string versionField, long version, Dictionary<string, object?> part,
        CancellationToken ct)
    {
        var response = await Http.PostAsJsonAsync($"{Index}/_update/{id}?retry_on_conflict=3", new
        {
            scripted_upsert = true,
            upsert = new { },
            script = new
            {
                source = $$"""
                    if (ctx._source.{{versionField}} != null && ctx._source.{{versionField}} >= params.version) {
                      ctx.op = 'none';
                    } else {
                      ctx._source.putAll(params.part);
                      ctx._source.{{versionField}} = params.version;
                    }
                    """,
                @params = new { version, part },
            },
        }, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonNode>(ct))!["result"]!.GetValue<string>() != "noop";
    }

    public async Task<ProductListing> Find(ProductQuery query, CancellationToken ct)
    {
        // A document the stock reached before the product is not a product yet.
        var shown = new List<object> { new { exists = new { field = ProductVersion } } };
        if (!query.IncludeInactive)
        {
            shown.Add(new { term = new { canBeSold = true } });
        }

        // A typo of a letter or two still matches; the name counts most.
        object text = string.IsNullOrWhiteSpace(query.Text)
            ? new { match_all = new { } }
            : new { multi_match = new { query = query.Text, fields = new[] { "name^3", "origin.text^2", "description" }, fuzziness = "AUTO" } };

        // The chosen filters narrow the hits after the counts are made, so the
        // counts still show what the other choices would give.
        var inStock = new { range = new { available = new { gt = 0 } } };
        var chosen = new List<object>();
        if (query.Origins.Count > 0)
        {
            chosen.Add(new { terms = new { origin = query.Origins } });
        }

        if (PriceRanges.Find(query.Price) is { } range)
        {
            chosen.Add(new { range = new { price = new { gte = range.From, lt = range.To } } });
        }

        if (query.InStock)
        {
            chosen.Add(inStock);
        }

        var response = await Http.PostAsJsonAsync($"{Index}/_search", new
        {
            from = (query.Page - 1) * query.PageSize,
            size = query.PageSize,
            track_total_hits = true,
            query = new { @bool = new { must = text, filter = shown } },
            post_filter = new { @bool = new { filter = chosen } },
            aggs = new
            {
                origins = new { terms = new { field = "origin", size = 50 } },
                prices = new
                {
                    range = new { field = "price", ranges = PriceRanges.All.Select(r => new { key = r.Key, from = r.From, to = r.To }) },
                },
                inStock = new { filter = inStock },
            },
            sort = Sort(query),
        }, Json, ct);
        response.EnsureSuccessStatusCode();

        var result = (await response.Content.ReadFromJsonAsync<JsonNode>(ct))!;
        var hits = result["hits"]!;
        var aggregations = result["aggregations"]!;
        return new ProductListing
        {
            Items = hits["hits"]!.AsArray().Select(h => Summary(h!)).ToList(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = hits["total"]!["value"]!.GetValue<int>(),
            Origins = aggregations["origins"]!["buckets"]!.AsArray()
                .Select(b => new OriginFacet { Origin = b!["key"]!.GetValue<string>(), Count = b["doc_count"]!.GetValue<int>() })
                .ToList(),
            Prices = PriceRanges.All
                .Zip(aggregations["prices"]!["buckets"]!.AsArray(),
                    (r, b) => new PriceFacet { Key = r.Key, From = r.From, To = r.To, Count = b!["doc_count"]!.GetValue<int>() })
                .ToList(),
            InStock = aggregations["inStock"]!["doc_count"]!.GetValue<int>(),
        };
    }

    private static ProductSummary Summary(JsonNode hit)
    {
        var product = hit["_source"].Deserialize<Indexed>(Read)!;
        return new ProductSummary
        {
            Id = Guid.Parse(hit["_id"]!.GetValue<string>()),
            Name = product.Name,
            Price = product.Price,
            StockQuantity = product.Available,
            IsActive = product.CanBeSold,
            Status = product.Status,
            CanBeSold = product.CanBeSold,
            CanBeSubscribed = product.CanBeSubscribed,
            ActiveSubscriptionCount = product.ActiveSubscriptionCount,
            RoastedOn = product.RoastedOn,
            Origin = product.Origin,
            ImageUrl = product.ImageUrl,
        };
    }

    private record Indexed(string Name, decimal Price, int? Available, string Status, bool CanBeSold,
        bool CanBeSubscribed, int ActiveSubscriptionCount, DateOnly? RoastedOn, string? Origin, string? ImageUrl);

    // Without an order asked for, the best match comes first when there is
    // text, the name otherwise.
    private static object[] Sort(ProductQuery query) => query.Sort switch
    {
        "price" => [new { price = "asc" }],
        "price_desc" => [new { price = "desc" }],
        "popular" => [new { activeSubscriptionCount = "desc" }, NameAscending],
        "name" => [NameAscending],
        _ when !string.IsNullOrWhiteSpace(query.Text) => ["_score", NameAscending],
        _ => [NameAscending],
    };

    private static readonly Dictionary<string, string> NameAscending = new() { ["name.sort"] = "asc" };
}
