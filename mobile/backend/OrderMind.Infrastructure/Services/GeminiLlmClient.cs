using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using OrderMind.Core.Interfaces;

namespace OrderMind.Infrastructure.Services;

public sealed class GeminiLlmClient : ILlmClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public GeminiLlmClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _apiKey = configuration["Llm:ApiKey"] ?? string.Empty;
        _model = configuration["Llm:Model"] ?? "gemini-2.5-flash";
    }

    public async Task<string> CompleteJsonAsync(
        string systemPrompt,
        string userText,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new InvalidOperationException(
                "Llm:ApiKey is missing. Set it via dotnet user-secrets or switch Llm:Provider to Fake.");
        }

        string url =
            $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

        var payload = new
        {
            systemInstruction = new
            {
                parts = new[] { new { text = systemPrompt } }
            },
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = userText } }
                }
            },
            generationConfig = new
            {
                temperature = 0,
                responseMimeType = "application/json"
            }
        };

        using HttpResponseMessage response = await _httpClient
            .PostAsJsonAsync(url, payload, cancellationToken)
            .ConfigureAwait(false);

        response.EnsureSuccessStatusCode();

        using JsonDocument doc = await JsonDocument
            .ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        string? text = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return text ?? "{}";
    }
}