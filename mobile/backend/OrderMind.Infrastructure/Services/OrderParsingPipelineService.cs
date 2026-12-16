using System.Text.Json;
using System.Text.RegularExpressions;
using OrderMind.Core.Interfaces;
using OrderMind.Dsa;
using OrderMind.Infrastructure.Prompts;

namespace OrderMind.Infrastructure.Services;

public sealed record OrderMatchSuggestionDto(
    string Candidate,
    int Distance,
    double Confidence);

public sealed record ParsedOrderItemDto(
    string RawText,
    string Name,
    decimal Quantity,
    string? Unit,
    string MatchedName,
    double Confidence,
    IReadOnlyList<OrderMatchSuggestionDto> Suggestions);

public sealed record ParsedOrderEnvelopeDto(
    bool Success,
    string? Error,
    string? CustomerName,
    string? CustomerPhone,
    bool IsUrgent,
    IReadOnlyList<ParsedOrderItemDto> Items);

public sealed class OrderParsingPipelineService(ILlmClient llmClient)
{
    private static readonly string[] DefaultCatalog =
    [
        "Dalda Ghee",
        "Dalda Cooking Oil",
        "Tapal Danedar Tea",
        "Surf Excel",
        "National Salt",
        "Shan Masala",
        "Nestle Everyday",
        "Habib Cooking Oil"
    ];

    public async Task<ParsedOrderEnvelopeDto> ParseAsync(
        string rawOrderText,
        IEnumerable<string>? productCatalog = null,
        CancellationToken cancellationToken = default)
    {
        string cleaned = CleanText(rawOrderText);
        if (string.IsNullOrWhiteSpace(cleaned))
        {
            return new ParsedOrderEnvelopeDto(false, "Order text is required.", null, null, false, []);
        }

        if (cleaned.Length > OrderParsePrompts.MaxOrderLength)
        {
            return new ParsedOrderEnvelopeDto(
                false,
                $"Order text exceeds {OrderParsePrompts.MaxOrderLength} characters.",
                null,
                null,
                false,
                []);
        }

        string[] catalog = (productCatalog ?? DefaultCatalog)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        string rawReply = await llmClient.CompleteJsonAsync(
            OrderParsePrompts.SystemPromptV1,
            cleaned,
            cancellationToken);

        if (!TryExtractJson(rawReply, out JsonDocument? doc) || doc is null)
        {
            string retryReply = await llmClient.CompleteJsonAsync(
                OrderParsePrompts.SystemPromptV1 + "\nReturn strictly valid JSON only.",
                cleaned,
                cancellationToken);

            if (!TryExtractJson(retryReply, out doc) || doc is null)
            {
                return new ParsedOrderEnvelopeDto(
                    false,
                    "AI could not produce valid JSON after retry.",
                    null,
                    null,
                    false,
                    []);
            }
        }

        using (doc)
        {
            JsonElement root = doc.RootElement;
            string? customerName = ReadNullableString(root, "customerName");
            string? customerPhone = ReadNullableString(root, "customerPhone");
            bool isUrgent = root.TryGetProperty("isUrgent", out var urgentEl) &&
                            urgentEl.ValueKind == JsonValueKind.True;

            var items = new List<ParsedOrderItemDto>();
            if (root.TryGetProperty("items", out var itemsEl) && itemsEl.ValueKind == JsonValueKind.Array)
            {
                foreach (var itemEl in itemsEl.EnumerateArray())
                {
                    string rawText = ReadNullableString(itemEl, "rawText") ?? string.Empty;
                    string name = ReadNullableString(itemEl, "name") ?? rawText;
                    decimal qty = itemEl.TryGetProperty("quantity", out var qEl) && qEl.TryGetDecimal(out var qVal) && qVal > 0
                        ? qVal
                        : 1m;
                    string? unit = ReadNullableString(itemEl, "unit");

                    var suggestions = RankCatalogCandidates(name, catalog, 3);
                    OrderMatchSuggestionDto best = suggestions.FirstOrDefault()
                                                   ?? new OrderMatchSuggestionDto(name, 0, 0.0);

                    items.Add(new ParsedOrderItemDto(
                        rawText,
                        name,
                        qty,
                        unit,
                        best.Candidate,
                        best.Confidence,
                        suggestions));
                }
            }

            return new ParsedOrderEnvelopeDto(true, null, customerName, customerPhone, isUrgent, items);
        }
    }

    private static IReadOnlyList<OrderMatchSuggestionDto> RankCatalogCandidates(
        string query,
        IEnumerable<string> catalog,
        int topN)
    {
        string q = (query ?? string.Empty).Trim();

        return catalog
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(candidate =>
            {
                int dist = LevenshteinMatcher.Distance(q, candidate);
                int maxLen = Math.Max(q.Length, candidate.Trim().Length);
                double confidence = maxLen == 0
                    ? 1.0
                    : Math.Clamp(Math.Round(1.0 - ((double)dist / maxLen), 2), 0.0, 1.0);

                return new OrderMatchSuggestionDto(candidate, dist, confidence);
            })
            .OrderBy(x => x.Distance)
            .ThenByDescending(x => x.Confidence)
            .ThenBy(x => x.Candidate, StringComparer.OrdinalIgnoreCase)
            .Take(Math.Max(1, topN))
            .ToList();
    }

    private static string CleanText(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        return Regex.Replace(input.Trim(), @"\s+", " ");
    }

    private static string? ReadNullableString(JsonElement obj, string prop)
    {
        if (!obj.TryGetProperty(prop, out var el)) return null;
        if (el.ValueKind == JsonValueKind.Null || el.ValueKind == JsonValueKind.String)
        {
            string? s = el.GetString();
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }
        return el.ToString();
    }

    private static bool TryExtractJson(string text, out JsonDocument? document)
    {
        document = null;
        if (string.IsNullOrWhiteSpace(text)) return false;

        int start = text.IndexOf('{');
        int end = text.LastIndexOf('}');
        if (start < 0 || end <= start) return false;

        string candidate = text[start..(end + 1)];
        try
        {
            document = JsonDocument.Parse(candidate);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}