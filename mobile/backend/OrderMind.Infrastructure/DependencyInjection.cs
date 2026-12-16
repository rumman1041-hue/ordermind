using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Llm;
using OrderMind.Infrastructure.Services;

namespace OrderMind.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAiOrderModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string provider = configuration["Llm:Provider"] ?? "Fake";

        if (string.Equals(provider, "Fake", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<ILlmClient, FakeLlmClient>();
        }
        else
        {
            throw new InvalidOperationException(
                $"Unsupported LLM provider '{provider}'. Configure a real provider or set Llm:Provider to 'Fake'.");
        }

        services.AddScoped<IAiOrderService, AiOrderService>();
        return services;
    }
}