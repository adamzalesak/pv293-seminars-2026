namespace Kofi.Search.Index;

// The price ranges the shop filters by; the key is what a filter sends back.
internal static class PriceRanges
{
    public static readonly IReadOnlyList<(string Key, decimal? From, decimal? To)> All =
    [
        ("-10", null, 10m),
        ("10-20", 10m, 20m),
        ("20-50", 20m, 50m),
        ("50-", 50m, null),
    ];

    public static (string Key, decimal? From, decimal? To)? Find(string? key) =>
        All.Where(r => r.Key == key).Select(r => ((string, decimal?, decimal?)?)r).FirstOrDefault();
}
