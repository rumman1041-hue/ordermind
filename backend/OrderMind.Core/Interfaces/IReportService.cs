using OrderMind.Core.Dtos.Reports;

namespace OrderMind.Core.Interfaces;

public interface IReportService
{
    Task<SummaryDto> GetSummaryAsync(int businessId, DateTime? from, DateTime? to);
    Task<List<DailySalesDto>> GetDailySalesAsync(int businessId, int days);
    Task<List<TopProductDto>> GetTopProductsAsync(int businessId, int limit, DateTime? from, DateTime? to);
}
