using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OrderMind.Api.Middleware;
using OrderMind.Core.Settings;

namespace OrderMind.Api.Extensions;

/// <summary>JWT bearer authentication. Called once from Program.cs.</summary>
public static class AuthModuleExtensions
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services, IConfiguration config)
    {
        var section = config.GetSection(JwtSettings.SectionName);
        services.Configure<JwtSettings>(section);

        var settings = section.Get<JwtSettings>() ?? new JwtSettings();
        if (string.IsNullOrWhiteSpace(settings.Key) || settings.Key.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key is missing or shorter than 32 characters. Run in backend/OrderMind.Api: " +
                "dotnet user-secrets set \"Jwt:Key\" \"<a random string of at least 32 characters>\"");
        }

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };

                // Answer 401 / 403 in the same JSON error format as every other error.
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        return ErrorHandlingMiddleware.WriteAsync(context.HttpContext, StatusCodes.Status401Unauthorized,
                            "You must be logged in.", null);
                    },
                    OnForbidden = context => ErrorHandlingMiddleware.WriteAsync(context.HttpContext,
                        StatusCodes.Status403Forbidden, "You do not have permission to do this.", null)
                };
            });

        services.AddAuthorization();
        return services;
    }
}
