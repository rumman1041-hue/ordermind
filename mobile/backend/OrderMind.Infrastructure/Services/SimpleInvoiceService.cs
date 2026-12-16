using System.Text;

namespace OrderMind.Infrastructure.Services;

public sealed record InvoiceLineDto(
    string ProductName,
    decimal Quantity,
    string? Unit,
    decimal UnitPrice)
{
    public decimal LineTotal => Math.Round(Quantity * UnitPrice, 2);
}

public sealed record InvoiceDto(
    string InvoiceNumber,
    int OrderId,
    string BusinessName,
    string CustomerName,
    DateTime CreatedAtUtc,
    IReadOnlyList<InvoiceLineDto> Items,
    decimal Subtotal,
    decimal TaxAmount,
    decimal GrandTotal);

public sealed class SimpleInvoiceService
{
    public InvoiceDto BuildSampleInvoice(int orderId)
    {
        var items = new List<InvoiceLineDto>
        {
            new("Dalda Ghee", 2m, "carton", 5400.00m),
            new("Tapal Danedar Tea", 3m, "pack", 1450.00m)
        };

        decimal subtotal = Math.Round(items.Sum(x => x.LineTotal), 2);
        decimal tax = 0.00m;
        decimal total = Math.Round(subtotal + tax, 2);

        return new InvoiceDto(
            $"INV-{DateTime.UtcNow:yyyyMMdd}-{orderId:D4}",
            orderId,
            "OrderMind Wholesale",
            "Ali Traders",
            DateTime.UtcNow,
            items,
            subtotal,
            tax,
            total);
    }

    public byte[] GenerateSimpleInvoiceReportBytes(InvoiceDto invoice)
    {
        var lines = new List<string>
        {
            $"INVOICE: {invoice.InvoiceNumber}",
            $"Business: {invoice.BusinessName}",
            $"Customer: {invoice.CustomerName}",
            $"Date (UTC): {invoice.CreatedAtUtc:yyyy-MM-dd HH:mm}",
            "----------------------------------------"
        };

        foreach (var item in invoice.Items)
        {
            lines.Add(
                $"{item.ProductName} | {item.Quantity} {item.Unit ?? ""} x {item.UnitPrice:0.00} = {item.LineTotal:0.00}");
        }

        lines.Add("----------------------------------------");
        lines.Add($"Grand Total: {invoice.GrandTotal:0.00}");

        return Encoding.UTF8.GetBytes(string.Join(Environment.NewLine, lines));
    }
}