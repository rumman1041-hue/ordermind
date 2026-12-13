// File: backend/OrderMind.Infrastructure/Products/ProductSearchIndex.cs
// Owner: Mehreen
// Your HashTable, filled with every way of naming a product:
//   "cheeni 50kg" -> Cheeni 50kg      (name)
//   "ch-50"       -> Cheeni 50kg      (SKU)
//   "cheeni"      -> Cheeni 50kg      (alias)
//   "sugar"       -> Cheeni 50kg      (alias)
// Used by BOTH the product list search (ProductService) and Momina's lookup
// (ProductLookup), so the matching rules are written once.

using OrderMind.Core.Entities;
using OrderMind.Dsa;

namespace OrderMind.Infrastructure.Products;

public class ProductSearchIndex
{
    private readonly HashTable<string, Product> _byKey;

    public ProductSearchIndex(IReadOnlyList<Product> products)
    {
        _byKey = new HashTable<string, Product>(Math.Max(8, products.Count * 2));

        foreach (Product p in products)
        {
            AddKey(p.Name, p);
            if (!string.IsNullOrWhiteSpace(p.Sku))
                AddKey(p.Sku, p);
            foreach (string alias in p.GetAliasList())
                AddKey(alias, p);
        }
    }

    // Exact match on name, SKU or alias, ignoring case and extra spaces. Null if none.
    // One HashTable lookup: O(1) on average, however many products there are.
    public Product? FindExact(string text)
    {
        string key = Normalize(text);
        if (key.Length == 0)
            return null;

        return _byKey.TryGet(key, out Product product) ? product : null;
    }

    // If two products share a name or alias, the FIRST one keeps it.
    private void AddKey(string text, Product product)
    {
        string key = Normalize(text);
        if (key.Length > 0 && !_byKey.Contains(key))
            _byKey.Add(key, product);
    }

    // "  Cheeni   50KG " -> "cheeni 50kg"
    // Lower-case, trimmed, and runs of spaces/tabs turned into one space,
    // because WhatsApp messages often have extra spaces.
    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "";

        var builder = new System.Text.StringBuilder(text.Length);
        bool lastWasSpace = false;

        foreach (char c in text.Trim())
        {
            if (char.IsWhiteSpace(c))
            {
                if (!lastWasSpace)
                    builder.Append(' ');
                lastWasSpace = true;
            }
            else
            {
                builder.Append(char.ToLowerInvariant(c));
                lastWasSpace = false;
            }
        }

        return builder.ToString();
    }

    // "Contains" match for the search box: "chee" is in "cheeni 50kg".
    // (key must already be normalized)
    public static bool ContainsKey(Product p, string key)
    {
        if (Normalize(p.Name).Contains(key)) return true;
        if (p.Sku != null && Normalize(p.Sku).Contains(key)) return true;
        foreach (string alias in p.GetAliasList())
        {
            if (Normalize(alias).Contains(key)) return true;
        }
        return false;
    }
}
