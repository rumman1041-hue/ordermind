// File: backend/OrderMind.Infrastructure/Inventory/InventoryModule.cs
// Owner: Mehreen
// UPDATED in Sprint 4 Part 2: IStockReportService added.

using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Services;

namespace OrderMind.Infrastructure.Inventory;

public static class InventoryModule
{
    public static IServiceCollection AddInventoryModule(this IServiceCollection services)
    {
        services.AddScoped<IStockService, StockService>();              // stock in / out / adjust
        services.AddScoped<IInventoryService, InventoryService>();      // order deduct / return
        services.AddScoped<IStockReportService, StockReportService>();  // low stock + history
        return services;
    }
}
