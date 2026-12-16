using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Users;

namespace OrderMind.Infrastructure.Auth;

/// <summary>Rumman's module: login/register and staff management.</summary>
public static class AccountModule
{
    public static IServiceCollection AddAccountModule(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
