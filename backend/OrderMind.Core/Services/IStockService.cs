// File: backend/OrderMind.Core/Services/IStockService.cs
// Owner: Mehreen
// Manual stock changes from the Stock in/out screen.
// (Order stock changes go through IInventoryService in Part 4.)

using OrderMind.Core.DTOs.Stock;

namespace OrderMind.Core.Services;

public interface IStockService
{
    Task<StockChangeResultDto> ChangeStockAsync(int productId, StockChangeRequest request);
}
