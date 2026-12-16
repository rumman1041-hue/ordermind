namespace OrderMind.Core.Models;

public sealed class ParsedOrderItem
{
    public string RawText { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1;
    public string? Unit { get; set; }
}

public sealed class ParsedOrderResult
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public bool IsUrgent { get; set; }
    public List<ParsedOrderItem> Items { get; set; } = new();
    public string RawResponse { get; set; } = string.Empty;
}