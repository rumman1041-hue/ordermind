// File: backend/OrderMind.Infrastructure/Customers/CustomersModule.cs
// Owner: Mehreen

using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Services;

namespace OrderMind.Infrastructure.Customers;

public static class CustomersModule
{
    public static IServiceCollection AddCustomersModule(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();

        // TEMPORARY: no Orders table yet. When Abeera's class exists, change this one line.
        services.AddScoped<ICustomerOrderHistory, NoOrderHistory>();

        return services;
    }
}
