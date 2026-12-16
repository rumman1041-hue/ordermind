using Microsoft.Extensions.Options;
using OrderMind.Core.Interfaces;
using OrderMind.Core.Settings;
using OrderMind.Infrastructure.Reports;

namespace OrderMind.Tests.Services;

/// <summary>Tests the parts of ReportService that do not use your DSA classes (those have their own tests in /Dsa).</summary>
public class ReportServiceSummaryTests
{
    private class FakeData : IReportDataSource
    {
        public List<OrderSaleRecord> Orders { get; } = new();

        public Task<IReadOnlyList<OrderSaleRecord>> GetOrdersAsync(int businessId, DateTime fromUtc, DateTime toUtc) =>
            Task.FromResult<IReadOnlyList<OrderSaleRecord>>(
                Orders.Where(o => o.CreatedAtUtc >= fromUtc && o.CreatedAtUtc < toUtc).ToList());

        public Task<IReadOnlyList<ProductSaleRecord>> GetProductSalesAsync(int businessId, DateTime fromUtc, DateTime toUtc) =>
            Task.FromResult<IReadOnlyList<ProductSaleRecord>>(Array.Empty<ProductSaleRecord>());

        public Task<int> GetLowStockCountAsync(int businessId) => Task.FromResult(3);
    }

    private class FixedTime : TimeProvider
    {
        private readonly DateTimeOffset _now;
        public FixedTime(DateTime utcNow) => _now = new DateTimeOffset(utcNow, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => _now;
    }

    // Now = 15 Dec 2026 10:00 UTC = 15:00 in Pakistan (UTC+5).
    private static ReportService Create(FakeData data) => new(
        data,
        new FixedTime(new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc)),
        Options.Create(new ReportSettings { UtcOffsetHours = 5 }));

    private static DateTime Utc(int day, int hour) => new(2026, 12, day, hour, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Summary_AddsUpSales_IgnoresCancelled_AndCountsEveryStatus()
    {
        var data = new FakeData();
        data.Orders.Add(new OrderSaleRecord(Utc(15, 6), 1000m, "Delivered"));
        data.Orders.Add(new OrderSaleRecord(Utc(14, 6), 500m, "Pending"));
        data.Orders.Add(new OrderSaleRecord(Utc(14, 7), 9999m, "Cancelled"));

        var summary = await Create(data).GetSummaryAsync(1, null, null);

        Assert.Equal(1500m, summary.TotalSales);
        Assert.Equal(2, summary.OrderCount);
        Assert.Equal(750m, summary.AverageOrderValue);
        Assert.Equal(1, summary.OrdersByStatus["Delivered"]);
        Assert.Equal(1, summary.OrdersByStatus["Cancelled"]);
        Assert.Equal(0, summary.OrdersByStatus["Shipped"]);
        Assert.Equal(3, summary.LowStockCount);
    }

    [Fact]
    public async Task Summary_TodayUsesLocalTime_NotUtc()
    {
        var data = new FakeData();
        // 14 Dec 20:00 UTC = 15 Dec 01:00 in Pakistan -> counts as TODAY (15 Dec).
        data.Orders.Add(new OrderSaleRecord(Utc(14, 20), 300m, "Pending"));
        // 14 Dec 18:00 UTC = 14 Dec 23:00 in Pakistan -> yesterday.
        data.Orders.Add(new OrderSaleRecord(Utc(14, 18), 700m, "Pending"));

        var summary = await Create(data).GetSummaryAsync(1, null, null);

        Assert.Equal(300m, summary.TodaySales);
        Assert.Equal(1000m, summary.TotalSales);
    }

    [Fact]
    public async Task Summary_NoOrders_ReturnsZerosNotErrors()
    {
        var summary = await Create(new FakeData()).GetSummaryAsync(1, null, null);

        Assert.Equal(0m, summary.TotalSales);
        Assert.Equal(0, summary.OrderCount);
        Assert.Equal(0m, summary.AverageOrderValue);
    }

    [Fact]
    public async Task Summary_FromAfterTo_Returns400()
    {
        await TestHelpers.AssertThrowsAppExceptionAsync(
            () => Create(new FakeData()).GetSummaryAsync(1, new DateTime(2026, 12, 20), new DateTime(2026, 12, 10)), 400);
    }

    [Fact]
    public async Task DailySalesAndTopProducts_RejectBadLimits()
    {
        var service = Create(new FakeData());

        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.GetDailySalesAsync(1, 0), 400);
        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.GetDailySalesAsync(1, 400), 400);
        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.GetTopProductsAsync(1, 0, null, null), 400);
    }
}
