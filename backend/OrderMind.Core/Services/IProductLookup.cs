// File: backend/OrderMind.Core/Services/IProductLookup.cs
// Owner: Mehreen (used by Momina's AI order matching)
//
// HOW MOMINA USES IT
//   For each line of a WhatsApp order ("5 bori cheeni"):
//     1. ProductDto? p = await _lookup.FindExactAsync("cheeni");
//        Found -> done (fast, exact).
//     2. Not found (spelling mistake, e.g. "cheenee"):
//        ProductDto[] all = await _lookup.GetAllForMatchingAsync();
//        and run her fuzzy matching on every name and alias.
//
//   Both calls in the same request share ONE loaded product list, so calling
//   FindExactAsync for 10 order lines reads the database only once.

using OrderMind.Core.DTOs.Products;

namespace OrderMind.Core.Services;

public interface IProductLookup
{
    // Exact match on name, SKU or alias (case and extra spaces ignored). Null if none.
    Task<ProductDto?> FindExactAsync(string nameOrAlias);

    // Every active product of the business, with aliases, for fuzzy matching.
    Task<ProductDto[]> GetAllForMatchingAsync();
}
