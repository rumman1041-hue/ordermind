using System.Text.Json;
using OrderMind.Core.Interfaces;
using OrderMind.Core.Models;

namespace OrderMind.Infrastructure.Services;

public sealed class AiOrderService : IAiOrderService
{
    private const string SystemPrompt =
        """
        You are an order-parsing assistant for distributors.
        Extract customerName, customerPhone, isUrgent, and items (rawText, name, quantity, unit).
        Return ONLY valid JSON matching that structure with no extra commentary.
        """;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly ILlmClient _llmClient;
    private readonly CatalogMatcher _catalogMatcher;

    public AiOrderService(ILlmClient llmClient, CatalogMatcher? catalogMatcher = null)
    {
        _llmClient = llmClient ?? throw new ArgumentNullException(nameof(llmClient));
        _catalogMatcher = catalogMatcher ?? new CatalogMatcher();
    }

    public async Task<ParsedOrderResult> ParseOrderAsync(
        string orderText,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(orderText))
        {
            return new ParsedOrderResult
            {
                IsSuccess = false,
                ErrorMessage = "Order text cannot be empty."
            };
        }

        string rawResponse = await _llmClient
            .CompleteJsonAsync(SystemPrompt, orderText.Trim(), cancellationToken)
            .ConfigureAwait(false);

        string cleanedJson = StripCodeFences(rawResponse);

        try
        {
            ParsedOrderResult? parsed = JsonSerializer.Deserialize<ParsedOrderResult>(
                cleanedJson,
                JsonOptions);

            if (parsed == null)
            {
                return new ParsedOrderResult
                {
                    IsSuccess = false,
                    ErrorMessage = "AI returned an empty JSON object.",
                    RawResponse = rawResponse
                };
            }

            parsed.Items ??= new List<ParsedOrderItem>();
            foreach (ParsedOrderItem item in parsed.Items)
            {
                string rawItemName = item.Name?.Trim() ?? string.Empty;
                item.RawText = string.IsNullOrWhiteSpace(item.RawText)
                    ? rawItemName
                    : item.RawText.Trim();

                string lookupTarget = string.IsNullOrWhiteSpace(rawItemName)
                    ? item.RawText
                    : rawItemName;

                item.Name = string.IsNullOrWhiteSpace(lookupTarget)
                    ? string.Empty
                    : _catalogMatcher.ResolveProductName(lookupTarget);

                item.Unit = string.IsNullOrWhiteSpace(item.Unit)
                    ? null
                    : item.Unit.Trim();
                if (item.Quantity <= 0)
                {
                    item.Quantity = 1;
                }
            }

            parsed.IsSuccess = true;
            parsed.ErrorMessage = null;
            parsed.RawResponse = rawResponse;
            return parsed;
        }
        catch (JsonException)
        {
            return new ParsedOrderResult
            {
                IsSuccess = false,
                ErrorMessage = "Failed to parse JSON response from AI client.",
                RawResponse = rawResponse
            };
        }
    }

    private static string StripCodeFences(string text)
    {
        string trimmed = text.Trim();
        if (!trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            return trimmed;
        }

        int firstNewLine = trimmed.IndexOf('\n');
        if (firstNewLine < 0)
        {
            return trimmed;
        }

        string withoutOpening = trimmed[(firstNewLine + 1)..];
        int closingFence = withoutOpening.LastIndexOf("```", StringComparison.Ordinal);
        if (closingFence >= 0)
        {
            withoutOpening = withoutOpening[..closingFence];
        }

        return withoutOpening.Trim();
    }
}