using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Services;
using OrderMind.Infrastructure.Llm;
namespace OrderMind.Infrastructure;

public static class AiModuleExtensions
{
    public static IServiceCollection AddAiModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<CatalogMatcher>();
        services.AddHttpClient<GeminiLlmClient>();

        string provider = configuration["Llm:Provider"] ?? "Fake";

        if (string.Equals(provider, "Gemini", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<ILlmClient>(sp => sp.GetRequiredService<GeminiLlmClient>());
        }
        else
        {
            services.AddScoped<ILlmClient, FakeLlmClient>();
        }

        services.AddScoped<IAiOrderService, AiOrderService>();
        return services;
    }
}