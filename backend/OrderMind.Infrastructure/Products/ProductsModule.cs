// File: backend/OrderMind.Infrastructure/Products/ProductsModule.cs
// Owner: Mehreen
// Project rule: each module registers its own services in its own extension method.
// Program.cs only calls builder.Services.AddProductsModule();
// UPDATED in Sprint 3 Part 5: IProductLookup added.

using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Services;

namespace OrderMind.Infrastructure.Products;

public static class ProductsModule
{
    public static IServiceCollection AddProductsModule(this IServiceCollection services)
    {
        // "Scoped" = one instance per HTTP request.
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductLookup, ProductLookup>();   // for Momina's AI matching
        return services;
    }
}
