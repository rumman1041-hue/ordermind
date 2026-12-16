using OrderMind.Core.Interfaces;

namespace OrderMind.Infrastructure.Llm;

public sealed class FakeLlmClient : ILlmClient
{
    public Task<string> CompleteJsonAsync(
        string systemPrompt,
        string userText,
        CancellationToken cancellationToken = default)
    {
        const string sampleOrderJson = """
        {
          "customerName": "Ali Traders",
          "customerPhone": null,
          "isUrgent": false,
          "items": [
            {
              "rawText": "2 carton dalda ghee",
              "name": "Dalda Ghee",
              "quantity": 2,
              "unit": "carton"
            }
          ]
        }
        """;

        return Task.FromResult(sampleOrderJson);
    }
}