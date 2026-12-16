using OrderMind.Dsa;

namespace OrderMind.Infrastructure.Services;

public sealed class ProductAutocompleteService
{
    private readonly Trie _trie = new();

    public ProductAutocompleteService(IEnumerable<string>? initialProducts = null)
    {
        foreach (string product in initialProducts ??
        [
            "Dalda Ghee",
            "Dalda Cooking Oil",
            "Tapal Danedar Tea",
            "Surf Excel",
            "National Salt",
            "Shan Masala",
            "Nestle Everyday"
        ])
        {
            _trie.Insert(product);
        }
    }

    public void AddProduct(string productName)
    {
        if (!string.IsNullOrWhiteSpace(productName))
        {
            _trie.Insert(productName.Trim());
        }
    }

    public IReadOnlyList<string> Suggest(string? prefix, int maxResults = 8)
    {
        if (string.IsNullOrWhiteSpace(prefix)) return [];
        return _trie.SearchPrefix(prefix.Trim(), Math.Clamp(maxResults, 1, 25));
    }
}