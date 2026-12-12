// File: backend/OrderMind.Infrastructure/Products/ProductsModule.cs
// Owner: Mehreen
// Project rule: each module registers its own services in its own extension method.
// Program.cs only calls builder.Services.AddProductsModule();

using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Services;

namespace OrderMind.Infrastructure.Products;

public static class ProductsModule
{
    public static IServiceCollection AddProductsModule(this IServiceCollection services)
    {
        // "Scoped" = one ProductService per HTTP request.
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
