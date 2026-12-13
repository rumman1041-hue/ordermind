// File: backend/OrderMind.Infrastructure/Inventory/StockReportService.cs
// Owner: Mehreen

using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Stock;
using OrderMind.Core.Entities;
using OrderMind.Core.Services;
using OrderMind.Dsa;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure.Inventory;

public class StockReportService : IStockReportService
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    // Heap priority: StockQty - MinStock. The most negative (most short) is "smallest",
    // so it comes out first. Same shortfall -> alphabetical by name.
    private static readonly IComparer<Product> MostShortFirst = Comparer<Product>.Create((a, b) =>
    {
        int result = (a.StockQty - a.MinStock).CompareTo(b.StockQty - b.MinStock);
        return result != 0 ? result : string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
    });

    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public StockReportService(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    // ======================= LOW STOCK (min-heap) =======================
    public async Task<PagedResult<LowStockItemDto>> GetLowStockAsync(int page, int pageSize)
    {
        (page, pageSize) = FixPaging(page, pageSize);

        // 1. Only the low products (the database filters, so few rows come back).
        Product[] low = await _db.Products
            .AsNoTracking()
            .Where(p => p.BusinessId == _user.BusinessId && p.IsActive && p.StockQty <= p.MinStock)
            .ToArrayAsync();

        // 2. Build the heap in one go (heapify, O(n)).
        var heap = new MinHeap<Product>(low, MostShortFirst);

        // 3. Take items out in order, but ONLY as many as this page needs.
        //    Page 1 of 5 items takes 5 out of the heap, not all of them:
        //    this "top-k" is where a heap beats sorting the whole list.
        int start = (page - 1) * pageSize;
        int end = Math.Min(start + pageSize, low.Length);
        var items = new LowStockItemDto[Math.Max(0, end - start)];

        for (int i = 0; i < end; i++)
        {
            Product p = heap.ExtractMin();
            if (i >= start)
                items[i - start] = ToDto(p);
        }

        return new PagedResult<LowStockItemDto>(items, low.Length, page);
    }

    // ======================= MOVEMENTS (history) =======================
    public async Task<PagedResult<StockMovementDto>> GetMovementsAsync(int productId, int page, int pageSize)
    {
        (page, pageSize) = FixPaging(page, pageSize);

        // Deleted products are included: their history should stay readable.
        bool exists = await _db.Products.AnyAsync(p => p.Id == productId && p.BusinessId == _user.BusinessId);
        if (!exists)
            throw new NotFoundException($"Product {productId} was not found.");

        IQueryable<StockMovement> query = _db.StockMovements
            .AsNoTracking()
            .Where(m => m.ProductId == productId && m.BusinessId == _user.BusinessId);

        int total = await query.CountAsync();

        // Sorting and paging happen IN THE DATABASE here, using the (ProductId, CreatedAt)
        // index from Sprint 1. History can grow to thousands of rows, so loading all of it
        // into memory just to sort it ourselves would be wasteful.
        StockMovement[] rows = await query
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync();

        var items = new StockMovementDto[rows.Length];
        for (int i = 0; i < rows.Length; i++)
            items[i] = StockService.ToDto(rows[i]);

        return new PagedResult<StockMovementDto>(items, total, page);
    }

    // ======================= HELPERS =======================
    private static (int page, int pageSize) FixPaging(int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = DefaultPageSize;
        if (pageSize > MaxPageSize) pageSize = MaxPageSize;
        return (page, pageSize);
    }

    private static LowStockItemDto ToDto(Product p) => new(
        p.Id, p.Name, p.Sku, p.Unit, p.StockQty, p.MinStock, p.MinStock - p.StockQty);
}
