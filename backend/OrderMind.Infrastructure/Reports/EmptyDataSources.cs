using OrderMind.Core.Interfaces;

namespace OrderMind.Infrastructure.Reports;

/// <summary>
/// Placeholder used until the Orders/Products tables are merged. Every report returns zeros,
/// so the endpoints and screens already work. Replace it with the EF version (see integration/).
/// </summary>
public class EmptyReportDataSource : IReportDataSource
{
    public Task<IReadOnlyList<OrderSaleRecord>> GetOrdersAsync(int businessId, DateTime fromUtc, DateTime toUtc)
        => Task.FromResult<IReadOnlyList<OrderSaleRecord>>(Array.Empty<OrderSaleRecord>());

    public Task<IReadOnlyList<ProductSaleRecord>> GetProductSalesAsync(int businessId, DateTime fromUtc, DateTime toUtc)
        => Task.FromResult<IReadOnlyList<ProductSaleRecord>>(Array.Empty<ProductSaleRecord>());

    public Task<int> GetLowStockCountAsync(int businessId) => Task.FromResult(0);
}

public class EmptyRouteDataSource : IRouteDataSource
{
    public Task<IReadOnlyDictionary<int, int>> GetShippedOrdersByAreaAsync(int businessId, DateTime fromUtc, DateTime toUtc)
        => Task.FromResult<IReadOnlyDictionary<int, int>>(new Dictionary<int, int>());
}
