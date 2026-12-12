// File: backend/OrderMind.Infrastructure/Inventory/InventoryModule.cs
// Owner: Mehreen
// Stock in/out now; IInventoryService (Deduct / Return for orders) is added here in Part 4.

using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Services;

namespace OrderMind.Infrastructure.Inventory;

public static class InventoryModule
{
    public static IServiceCollection AddInventoryModule(this IServiceCollection services)
    {
        services.AddScoped<IStockService, StockService>();
        return services;
    }
}
