using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Llm;
using OrderMind.Infrastructure.Services;
using Xunit;

namespace OrderMind.Tests;

public sealed class AiOrderServiceTests
{
    private sealed class FixedResponseLlmClient(string response) : ILlmClient
    {
        public Task<string> CompleteJsonAsync(
            string systemPrompt,
            string userText,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(response);
    }

    [Fact]
    public async Task ParseOrderAsync_WithFakeLlmClient_ReturnsParsedItems()
    {
        var service = new AiOrderService(new FakeLlmClient());

        var result = await service.ParseOrderAsync("2 carton dalda ghee for Ali Traders");

        Assert.True(result.IsSuccess);
        Assert.Equal("Ali Traders", result.CustomerName);
        Assert.Single(result.Items);
        Assert.Equal("Dalda Ghee", result.Items[0].Name);
        Assert.Equal(2, result.Items[0].Quantity);
    }

    [Fact]
    public async Task ParseOrderAsync_MarkdownFencedJson_ParsesCleanly()
    {
        const string fencedJson = """
        ```json
        {
          "customerName": "Zain Store",
          "customerPhone": "03001234567",
          "isUrgent": true,
          "items": [
            { "rawText": "5 bag sugar", "name": "Sugar", "quantity": 5, "unit": "bag" }
          ]
        }
        ```
        """;

        var service = new AiOrderService(new FixedResponseLlmClient(fencedJson));
        var result = await service.ParseOrderAsync("Urgent 5 bag sugar");

        Assert.True(result.IsSuccess);
        Assert.True(result.IsUrgent);
        Assert.Equal("Zain Store", result.CustomerName);
        Assert.Equal("Sugar", result.Items[0].Name);
    }

    [Fact]
    public async Task ParseOrderAsync_InvalidJson_ReturnsFailedResultWithoutThrowing()
    {
        var service = new AiOrderService(new FixedResponseLlmClient("not valid json"));

        var result = await service.ParseOrderAsync("Some order text");

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
    }
}