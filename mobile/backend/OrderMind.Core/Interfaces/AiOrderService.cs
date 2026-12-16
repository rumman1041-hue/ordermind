using OrderMind.Core.Models;

namespace OrderMind.Core.Interfaces;

public interface IAiOrderService
{
    Task<ParsedOrderResult> ParseOrderAsync(
        string orderText,
        CancellationToken cancellationToken = default);
}