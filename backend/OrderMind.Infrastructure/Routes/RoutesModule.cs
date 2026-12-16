using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Areas;
using OrderMind.Infrastructure.Reports;

namespace OrderMind.Infrastructure.Routes;

/// <summary>Rumman's module: delivery areas graph and today's route.</summary>
public static class RoutesModule
{
    public static IServiceCollection AddRoutesModule(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IAreaService, AreaService>();
        services.AddScoped<IRouteService, RouteService>();

        // TODO after Orders/Customers are merged: replace with EfRouteDataSource (see integration/).
        services.AddScoped<IRouteDataSource, EmptyRouteDataSource>();
        return services;
    }
}
