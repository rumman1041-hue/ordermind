using OrderMind.Dsa;

namespace OrderMind.Infrastructure.Services;

public sealed class CatalogMatcher
{
    private readonly Trie _trie = new();
    private readonly List<string> _catalog;

    public CatalogMatcher(IEnumerable<string>? catalog = null)
    {
        var items = (catalog ?? DefaultCatalog)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        _catalog = items;

        foreach (var item in _catalog)
        {
            _trie.Insert(item);
        }
    }

    private static readonly IReadOnlyList<string> DefaultCatalog =
    [
        "Dalda Ghee",
        "Habib Cooking Oil",
        "National Salt",
        "Shan Masala",
        "Tapal Danedar Tea",
        "Nestle Everyday",
        "Surf Excel",
        "Lifebuoy Soap"
    ];

    public string ResolveProductName(string? rawName)
    {
        var candidate = (rawName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(candidate))
        {
            return string.Empty;
        }

        // 1. Exact case-insensitive catalog match
        var exact = _catalog.FirstOrDefault(x =>
            string.Equals(x, candidate, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
        {
            return exact;
        }

        // 2. Prefix match via Trie (e.g. "dalda" -> "Dalda Ghee")
        var prefixMatches = _trie.SearchPrefix(candidate, maxResults: 5);
        if (prefixMatches.Count > 0)
        {
            var matched = _catalog.FirstOrDefault(x =>
                prefixMatches.Any(p => x.StartsWith(p, StringComparison.OrdinalIgnoreCase)));
            if (matched is not null)
            {
                return matched;
            }
        }

        // 3. Typo / fuzzy match via LevenshteinMatcher
        string? bestMatch = null;
        int bestDistance = int.MaxValue;

        foreach (var item in _catalog)
        {
            int dist = LevenshteinMatcher.Distance(candidate, item);

            // Compare against full catalog name and first word (e.g. "dlda ghee" vs "Dalda Ghee")
            var firstWord = item.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? item;
            int firstWordDist = LevenshteinMatcher.Distance(candidate, firstWord);
            int effectiveDist = Math.Min(dist, firstWordDist);

            if (effectiveDist < bestDistance)
            {
                bestDistance = effectiveDist;
                bestMatch = item;
            }
        }

        int allowedMaxDistance = Math.Max(2, candidate.Length / 2);
        if (bestMatch is not null && LevenshteinMatcher.IsWithinDistance(candidate, bestMatch, allowedMaxDistance)
            || (bestMatch is not null && bestDistance <= 2))
        {
            return bestMatch;
        }

        return candidate;
    }
}