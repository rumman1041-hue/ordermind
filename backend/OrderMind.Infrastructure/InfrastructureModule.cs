using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Auth;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure;

/// <summary>
/// Registers the shared infrastructure: the database and the token service.
/// Each other module (Products, Orders, AI...) adds its OWN AddXxxModule() in its own file.
/// </summary>
public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructureModule(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Missing connection string. Run in backend/OrderMind.Api: " +
                "dotnet user-secrets set \"ConnectionStrings:Default\" \"<your connection string>\"");
        }

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<ITokenService, JwtTokenService>();
        return services;
    }
}
