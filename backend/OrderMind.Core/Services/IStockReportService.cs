// File: backend/OrderMind.Core/Services/IStockReportService.cs
// Owner: Mehreen
// Read-only stock views: the low-stock list and a product's stock history.

using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Stock;

namespace OrderMind.Core.Services;

public interface IStockReportService
{
    // Products with StockQty <= MinStock, MOST SHORT FIRST (built with the min-heap).
    Task<PagedResult<LowStockItemDto>> GetLowStockAsync(int page, int pageSize);

    // Stock history of one product, newest first.
    Task<PagedResult<StockMovementDto>> GetMovementsAsync(int productId, int page, int pageSize);
}
