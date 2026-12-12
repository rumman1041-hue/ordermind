// File: backend/OrderMind.Infrastructure/Products/ProductService.cs
// Owner: Mehreen
// The "brain" of the products module: loads products, searches with the HashTable and
// linear search, sorts with quick sort + merge sort, pages, validates and saves.

using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Products;
using OrderMind.Core.Entities;
using OrderMind.Core.Services;
using OrderMind.Dsa;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure.Products;

public class ProductService : IProductService
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;
    private const string AllowedSorts = "name, name_desc, price, price_desc, stock, stock_desc";

    // Comparers: each one says which of two products comes first.
    private static readonly IComparer<Product> ByName =
        Comparer<Product>.Create((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
    private static readonly IComparer<Product> ByNameDesc =
        Comparer<Product>.Create((a, b) => string.Compare(b.Name, a.Name, StringComparison.OrdinalIgnoreCase));
    private static readonly IComparer<Product> ByPrice =
        Comparer<Product>.Create((a, b) => a.Price.CompareTo(b.Price));
    private static readonly IComparer<Product> ByPriceDesc =
        Comparer<Product>.Create((a, b) => b.Price.CompareTo(a.Price));
    private static readonly IComparer<Product> ByStock =
        Comparer<Product>.Create((a, b) => a.StockQty.CompareTo(b.StockQty));
    private static readonly IComparer<Product> ByStockDesc =
        Comparer<Product>.Create((a, b) => b.StockQty.CompareTo(a.StockQty));

    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public ProductService(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    // ======================= LIST (search + sort + page) =======================
    public async Task<PagedResult<ProductDto>> ListAsync(string? search, string? sort, int page, int pageSize)
    {
        // 1. Fix bad paging values instead of failing.
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = DefaultPageSize;
        if (pageSize > MaxPageSize) pageSize = MaxPageSize;

        string? sortKey = string.IsNullOrWhiteSpace(sort) ? null : sort.Trim().ToLowerInvariant();
        if (sortKey != null && GetComparer(sortKey) == null)
            throw Invalid("sort", $"Unknown sort value. Use one of: {AllowedSorts}.");

        // 2. Load this business's active products. A small wholesaler has hundreds to a few
        //    thousand products, so it is fine to search and sort them in memory with our own classes.
        Product[] products = await _db.Products
            .AsNoTracking()
            .Where(p => p.BusinessId == _user.BusinessId && p.IsActive)
            .ToArrayAsync();

        // 3. Search, then sort.
        Product[] result;
        if (string.IsNullOrWhiteSpace(search))
        {
            result = Sort(products, sortKey ?? "name");
        }
        else
        {
            Product[] found = Search(products, Normalize(search));
            // With a search and no sort, keep "best match first" order from Search().
            result = sortKey == null ? found : Sort(found, sortKey);
        }

        // 4. Cut out the requested page.
        int total = result.Length;
        int start = (page - 1) * pageSize;
        int count = Math.Max(0, Math.Min(pageSize, total - start));

        ProductDto[] items = new ProductDto[count];
        for (int i = 0; i < count; i++)
            items[i] = ToDto(result[start + i]);

        return new PagedResult<ProductDto>(items, total, page);
    }

    // SEARCH: exact match through the HashTable (fast), then "contains" matches through
    // linear search. Exact match comes first, then the rest in name order.
    private static Product[] Search(Product[] products, string key)
    {
        // Build the HashTable: every name, SKU and alias (lower-case) points to its product.
        var index = new HashTable<string, Product>(Math.Max(8, products.Length * 2));
        foreach (Product p in products)
        {
            AddKey(index, Normalize(p.Name), p);
            if (!string.IsNullOrWhiteSpace(p.Sku))
                AddKey(index, Normalize(p.Sku), p);
            foreach (string alias in p.GetAliasList())
                AddKey(index, alias, p);
        }

        bool hasExact = index.TryGet(key, out Product exact);

        // Everything else that CONTAINS the text ("che" finds "Cheeni").
        Product[] contains = Searching.LinearSearchAll(products,
            p => !(hasExact && p.Id == exact.Id) && Matches(p, key));
        Product[] containsByName = Sorting.MergeSort(contains, ByName);

        if (!hasExact)
            return containsByName;

        // Put the exact match in front.
        Product[] result = new Product[containsByName.Length + 1];
        result[0] = exact;
        for (int i = 0; i < containsByName.Length; i++)
            result[i + 1] = containsByName[i];
        return result;
    }

    // If two products share a key, the first one keeps it.
    private static void AddKey(HashTable<string, Product> index, string key, Product product)
    {
        if (key.Length > 0 && !index.Contains(key))
            index.Add(key, product);
    }

    private static bool Matches(Product p, string key)
    {
        if (Normalize(p.Name).Contains(key)) return true;
        if (p.Sku != null && Normalize(p.Sku).Contains(key)) return true;
        foreach (string alias in p.GetAliasList())
        {
            if (alias.Contains(key)) return true;
        }
        return false;
    }

    // SORT: first quick sort by name (fast, stability not needed here), then, for price or
    // stock, merge sort by that column. Merge sort is STABLE, so products with the same
    // price stay in name order.
    private static Product[] Sort(Product[] products, string sortKey)
    {
        if (sortKey == "name_desc")
            return Sorting.QuickSort(products, ByNameDesc);

        Product[] byName = Sorting.QuickSort(products, ByName);
        if (sortKey == "name")
            return byName;

        return Sorting.MergeSort(byName, GetComparer(sortKey)!);
    }

    private static IComparer<Product>? GetComparer(string sortKey) => sortKey switch
    {
        "name" => ByName,
        "name_desc" => ByNameDesc,
        "price" => ByPrice,
        "price_desc" => ByPriceDesc,
        "stock" => ByStock,
        "stock_desc" => ByStockDesc,
        _ => null
    };

    // ======================= GET ONE =======================
    public async Task<ProductDto> GetAsync(int id)
    {
        Product product = await FindAsync(id, tracked: false);
        return ToDto(product);
    }

    // ======================= CREATE =======================
    public async Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        var errors = ValidateCommon(request.Name, request.Unit, request.Price, request.MinStock, request.Aliases);
        if (request.StockQty < 0)
            errors["stockQty"] = new[] { "Opening stock cannot be negative." };

        string? sku = CleanSku(request.Sku);
        if (sku != null && await SkuTakenAsync(sku, excludeId: null))
            errors["sku"] = new[] { "Another product already uses this SKU." };

        if (errors.Count > 0)
            throw new ValidationFailedException("Invalid product.", errors);

        DateTime now = DateTime.UtcNow;
        var product = new Product
        {
            BusinessId = _user.BusinessId,
            Name = request.Name!.Trim(),
            Sku = sku,
            Aliases = CleanAliases(request.Aliases),
            Unit = request.Unit!.Trim().ToLowerInvariant(),
            Price = Math.Round(request.Price, 2),
            StockQty = request.StockQty,
            MinStock = request.MinStock,
            CreatedAt = now,
            UpdatedAt = now
        };

        // Opening stock is recorded as a StockMovement, so the history always adds up.
        if (product.StockQty > 0)
        {
            product.StockMovements.Add(new StockMovement
            {
                BusinessId = _user.BusinessId,
                Type = StockMovementType.StockIn,
                Quantity = product.StockQty,
                BalanceAfter = product.StockQty,
                Note = "Opening stock",
                CreatedAt = now
            });
        }

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return ToDto(product);
    }

    // ======================= UPDATE =======================
    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request)
    {
        Product product = await FindAsync(id, tracked: true);

        var errors = ValidateCommon(request.Name, request.Unit, request.Price, request.MinStock, request.Aliases);
        string? sku = CleanSku(request.Sku);
        if (sku != null && await SkuTakenAsync(sku, excludeId: id))
            errors["sku"] = new[] { "Another product already uses this SKU." };

        if (errors.Count > 0)
            throw new ValidationFailedException("Invalid product.", errors);

        product.Name = request.Name!.Trim();
        product.Sku = sku;
        product.Aliases = CleanAliases(request.Aliases);
        product.Unit = request.Unit!.Trim().ToLowerInvariant();
        product.Price = Math.Round(request.Price, 2);
        product.MinStock = request.MinStock;
        product.UpdatedAt = DateTime.UtcNow;
        // StockQty is NOT changed here on purpose.

        await _db.SaveChangesAsync();
        return ToDto(product);
    }

    // ======================= DELETE (soft) =======================
    // The row stays so old orders still show the product; it just disappears from lists.
    public async Task DeleteAsync(int id)
    {
        Product product = await FindAsync(id, tracked: true);
        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    // ======================= HELPERS =======================

    // Finds an ACTIVE product of THIS business. Another business's product gives 404, never its data.
    private async Task<Product> FindAsync(int id, bool tracked)
    {
        IQueryable<Product> query = _db.Products;
        if (!tracked)
            query = query.AsNoTracking();

        Product? product = await query.FirstOrDefaultAsync(
            p => p.Id == id && p.BusinessId == _user.BusinessId && p.IsActive);

        return product ?? throw new NotFoundException($"Product {id} was not found.");
    }

    private Task<bool> SkuTakenAsync(string sku, int? excludeId)
    {
        // Includes deleted products, because the database's unique index includes them too.
        return _db.Products.AnyAsync(p =>
            p.BusinessId == _user.BusinessId && p.Sku == sku && (excludeId == null || p.Id != excludeId));
    }

    private static Dictionary<string, string[]> ValidateCommon(
        string? name, string? unit, decimal price, int minStock, string[]? aliases)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(name))
            errors["name"] = new[] { "Name is required." };
        else if (name.Trim().Length > 150)
            errors["name"] = new[] { "Name must be 150 characters or fewer." };

        if (string.IsNullOrWhiteSpace(unit))
            errors["unit"] = new[] { "Unit is required (for example bag, carton, kg, piece)." };
        else if (unit.Trim().Length > 20)
            errors["unit"] = new[] { "Unit must be 20 characters or fewer." };

        if (price <= 0)
            errors["price"] = new[] { "Price must be greater than 0." };

        if (minStock < 0)
            errors["minStock"] = new[] { "Minimum stock cannot be negative." };

        if (aliases != null)
        {
            foreach (string alias in aliases)
            {
                if (alias != null && alias.Contains(','))
                {
                    errors["aliases"] = new[] { "An alias cannot contain a comma." };
                    break;
                }
            }
            string? joined = CleanAliases(aliases);
            if (joined != null && joined.Length > 500)
                errors["aliases"] = new[] { "Aliases are too long (500 characters in total)." };
        }

        return errors;
    }

    // " Cheeni " -> "cheeni". Used for every search key, so case and spaces never matter.
    private static string Normalize(string text) => text.Trim().ToLowerInvariant();

    private static string? CleanSku(string? sku)
    {
        if (string.IsNullOrWhiteSpace(sku)) return null;
        return sku.Trim().ToUpperInvariant();
    }

    // ["Sugar ", "", "sugar", "Shakar"] -> "sugar, shakar"
    private static string? CleanAliases(string[]? aliases)
    {
        if (aliases == null) return null;

        string[] cleaned = aliases
            .Where(a => !string.IsNullOrWhiteSpace(a))
            .Select(a => a.Trim().ToLowerInvariant())
            .Distinct()
            .ToArray();

        return cleaned.Length == 0 ? null : string.Join(", ", cleaned);
    }

    private static ValidationFailedException Invalid(string field, string message)
    {
        return new ValidationFailedException("Invalid request.",
            new Dictionary<string, string[]> { [field] = new[] { message } });
    }

    // SQL Server gives dates back without "this is UTC", so we mark them as UTC.
    // Then JSON shows them ending in "Z" (project rule: ISO 8601 UTC).
    private static DateTime Utc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

    private static ProductDto ToDto(Product p) => new(
        p.Id,
        p.Name,
        p.Sku,
        p.GetAliasList().ToArray(),
        p.Unit,
        p.Price,
        p.StockQty,
        p.MinStock,
        p.StockQty <= p.MinStock,
        Utc(p.CreatedAt),
        Utc(p.UpdatedAt));
}
