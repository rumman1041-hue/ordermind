using Microsoft.Extensions.Options;
using OrderMind.Core.Dtos.Reports;
using OrderMind.Core.Exceptions;
using OrderMind.Core.Interfaces;
using OrderMind.Core.Settings;
using OrderMind.Dsa;

namespace OrderMind.Infrastructure.Reports;

/// <summary>
/// Dashboard numbers. "Today" and day buckets use the shop's local time (UTC + ReportSettings.UtcOffsetHours).
/// Uses YOUR hand-written SlidingWindow and TopK from OrderMind.Dsa.
/// </summary>
public class ReportService : IReportService
{
    private static readonly string[] AllStatuses = { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" };
    private const string Cancelled = "Cancelled";

    private readonly IReportDataSource _data;
    private readonly TimeProvider _time;
    private readonly ReportSettings _settings;

    public ReportService(IReportDataSource data, TimeProvider time, IOptions<ReportSettings> settings)
    {
        _data = data;
        _time = time;
        _settings = settings.Value;
    }

    public async Task<SummaryDto> GetSummaryAsync(int businessId, DateTime? from, DateTime? to)
    {
        var today = LocalToday();
        var toDate = (to ?? today).Date;
        var fromDate = (from ?? toDate.AddDays(-29)).Date;
        ValidateRange(fromDate, toDate);

        var orders = await _data.GetOrdersAsync(businessId, ToUtc(fromDate), ToUtc(toDate.AddDays(1)));
        var todayOrders = await _data.GetOrdersAsync(businessId, ToUtc(today), ToUtc(today.AddDays(1)));

        var counted = orders.Where(o => o.Status != Cancelled).ToList();
        var totalSales = counted.Sum(o => o.Total);

        var byStatus = AllStatuses.ToDictionary(s => s, _ => 0);
        foreach (var order in orders)
        {
            byStatus[order.Status] = byStatus.TryGetValue(order.Status, out var n) ? n + 1 : 1;
        }

        return new SummaryDto
        {
            From = fromDate,
            To = toDate,
            TotalSales = totalSales,
            OrderCount = counted.Count,
            AverageOrderValue = counted.Count == 0 ? 0 : Math.Round(totalSales / counted.Count, 2),
            TodaySales = todayOrders.Where(o => o.Status != Cancelled).Sum(o => o.Total),
            OrdersByStatus = byStatus,
            LowStockCount = await _data.GetLowStockCountAsync(businessId)
        };
    }

    public async Task<List<DailySalesDto>> GetDailySalesAsync(int businessId, int days)
    {
        if (days < 1 || days > 365)
        {
            throw AppException.BadRequest("days must be between 1 and 365.");
        }

        const int window = 7;
        var today = LocalToday();
        var firstDay = today.AddDays(-(days - 1));
        var warmUpStart = firstDay.AddDays(-(window - 1)); // 6 extra days so the first average is a full 7-day one

        var orders = await _data.GetOrdersAsync(businessId, ToUtc(warmUpStart), ToUtc(today.AddDays(1)));

        // One slot per calendar day, starting at warmUpStart.
        var totals = new decimal[days + window - 1];
        foreach (var order in orders.Where(o => o.Status != Cancelled))
        {
            var index = (int)(order.CreatedAtUtc.AddHours(_settings.UtcOffsetHours).Date - warmUpStart).TotalDays;
            if (index >= 0 && index < totals.Length)
            {
                totals[index] += order.Total;
            }
        }

        var averages = SlidingWindow.MovingAverage(totals, window);

        var result = new List<DailySalesDto>(days);
        for (var i = 0; i < days; i++)
        {
            var slot = i + window - 1;
            result.Add(new DailySalesDto
            {
                Date = firstDay.AddDays(i),
                Total = totals[slot],
                MovingAverage7 = Math.Round(averages[slot], 2)
            });
        }
        return result;
    }

    public async Task<List<TopProductDto>> GetTopProductsAsync(int businessId, int limit, DateTime? from, DateTime? to)
    {
        if (limit < 1 || limit > 50)
        {
            throw AppException.BadRequest("limit must be between 1 and 50.");
        }

        var toDate = (to ?? LocalToday()).Date;
        var fromDate = (from ?? toDate.AddDays(-29)).Date;
        ValidateRange(fromDate, toDate);

        var sales = await _data.GetProductSalesAsync(businessId, ToUtc(fromDate), ToUtc(toDate.AddDays(1)));

        // "Larger" = sold more units; if tied, more revenue.
        var comparer = Comparer<ProductSaleRecord>.Create((a, b) =>
        {
            var byQuantity = a.Quantity.CompareTo(b.Quantity);
            return byQuantity != 0 ? byQuantity : a.Revenue.CompareTo(b.Revenue);
        });

        return TopK.Select(sales, limit, comparer)
            .Select(p => new TopProductDto
            {
                ProductId = p.ProductId,
                Name = p.Name,
                QuantitySold = p.Quantity,
                Revenue = p.Revenue
            })
            .ToList();
    }

    private DateTime LocalToday() => _time.GetUtcNow().UtcDateTime.AddHours(_settings.UtcOffsetHours).Date;

    /// <summary>Start of a LOCAL day, expressed in UTC.</summary>
    private DateTime ToUtc(DateTime localDate) =>
        DateTime.SpecifyKind(localDate.AddHours(-_settings.UtcOffsetHours), DateTimeKind.Utc);

    private static void ValidateRange(DateTime from, DateTime to)
    {
        if (from > to)
        {
            throw AppException.BadRequest("'from' must be on or before 'to'.");
        }
        if ((to - from).TotalDays > 366)
        {
            throw AppException.BadRequest("The date range is too long (maximum 366 days).");
        }
    }
}
