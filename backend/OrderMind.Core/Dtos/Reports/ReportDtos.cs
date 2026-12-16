namespace OrderMind.Core.Dtos.Reports;

public class SummaryDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal TotalSales { get; set; }
    public int OrderCount { get; set; }
    public decimal AverageOrderValue { get; set; }
    public decimal TodaySales { get; set; }
    public Dictionary<string, int> OrdersByStatus { get; set; } = new();
    public int LowStockCount { get; set; }
}

public class DailySalesDto
{
    public DateTime Date { get; set; }
    public decimal Total { get; set; }
    /// <summary>Average of this day and the 6 days before it (fewer at the start of the range).</summary>
    public decimal MovingAverage7 { get; set; }
}

public class TopProductDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}
