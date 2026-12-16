namespace OrderMind.Core.Interfaces;

/// <summary>One order, reduced to what the reports need.</summary>
/// <param name="CreatedAtUtc">When the order was created (UTC).</param>
/// <param name="Total">Order total (after discount).</param>
/// <param name="Status">Pending, Processing, Shipped, Delivered or Cancelled.</param>
public record OrderSaleRecord(DateTime CreatedAtUtc, decimal Total, string Status);

/// <summary>Total sold of one product in a date range (already added up per product).</summary>
public record ProductSaleRecord(int ProductId, string Name, decimal Quantity, decimal Revenue);

/// <summary>
/// The ONLY place the report code touches the Orders / OrderItems / Products tables.
/// The real EF implementation is written once Abeera's and Mehreen's entities are merged
/// (see integration/EfReportDataSource.cs.txt). Until then EmptyReportDataSource returns no data.
/// </summary>
public interface IReportDataSource
{
    /// <summary>All orders of the business with CreatedAt in [fromUtc, toUtc), including cancelled ones.</summary>
    Task<IReadOnlyList<OrderSaleRecord>> GetOrdersAsync(int businessId, DateTime fromUtc, DateTime toUtc);

    /// <summary>Per-product quantity and revenue from NON-cancelled orders created in [fromUtc, toUtc).</summary>
    Task<IReadOnlyList<ProductSaleRecord>> GetProductSalesAsync(int businessId, DateTime fromUtc, DateTime toUtc);

    /// <summary>Number of active products whose StockQty is below MinStock.</summary>
    Task<int> GetLowStockCountAsync(int businessId);
}

/// <summary>Same idea for the delivery route: which areas do today's shipped orders go to?</summary>
public interface IRouteDataSource
{
    /// <summary>
    /// For orders with Status = Shipped that were shipped in [fromUtc, toUtc): AreaId (from the customer) -> number of orders.
    /// Customers without an area are skipped.
    /// </summary>
    Task<IReadOnlyDictionary<int, int>> GetShippedOrdersByAreaAsync(int businessId, DateTime fromUtc, DateTime toUtc);
}
