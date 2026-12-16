using OrderMind.Core.Interfaces;
using OrderMind.Dsa;
using OrderMind.Infrastructure.Prompts;
using OrderMind.Infrastructure.Services;
using Xunit;

namespace OrderMind.Tests;

public sealed class Sprint3To6Tests
{
    private sealed class SequenceLlmClient(params string[] responses) : ILlmClient
    {
        private int _index;

        public Task<string> CompleteJsonAsync(
            string systemPrompt,
            string userPrompt,
            CancellationToken cancellationToken = default)
        {
            string reply = responses[Math.Min(_index, responses.Length - 1)];
            _index++;
            return Task.FromResult(reply);
        }
    }

    [Fact]
    public void LevenshteinMatcher_TypoDistance_WorksAsExpected()
    {
        int dist = LevenshteinMatcher.Distance("dlda ghee", "dalda ghee");
        Assert.Equal(1, dist);
    }

    [Fact]
    public async Task OrderParsingPipeline_RetriesOnceWhenFirstJsonIsInvalid()
    {
        var pipeline = new OrderParsingPipelineService(
            new SequenceLlmClient(
                "Sorry, not JSON at all!",
                """{"customerName":"Al-Madina Store","customerPhone":null,"isUrgent":true,"items":[{"rawText":"3 carton dalda ghee","name":"dalda ghee","quantity":3,"unit":"carton"}]}"""));

        var result = await pipeline.ParseAsync("3 carton dalda ghee urgent Al-Madina Store");

        Assert.True(result.Success);
        Assert.True(result.IsUrgent);
        Assert.Equal("Al-Madina Store", result.CustomerName);
        Assert.Single(result.Items);
        Assert.Equal("Dalda Ghee", result.Items[0].MatchedName);
    }

    [Fact]
    public async Task OrderParsingPipeline_RejectsMessageOver1000Chars()
    {
        var pipeline = new OrderParsingPipelineService(new SequenceLlmClient("{}"));

        string longMessage = new('a', OrderParsePrompts.MaxOrderLength + 5);
        var result = await pipeline.ParseAsync(longMessage);

        Assert.False(result.Success);
        Assert.Contains("1000", result.Error ?? string.Empty);
    }

    [Fact]
    public void InvoiceAndAutocomplete_StandaloneServices_WorkCleanly()
    {
        var invoiceService = new SimpleInvoiceService();
        var invoice = invoiceService.BuildSampleInvoice(42);
        byte[] reportBytes = invoiceService.GenerateSimpleInvoiceReportBytes(invoice);

        var autocomplete = new ProductAutocompleteService();
        var matches = autocomplete.Suggest("dal");

        Assert.Equal(15150.00m, invoice.GrandTotal);
        Assert.NotEmpty(reportBytes);
        Assert.Contains("dalda ghee", matches);
    }
}