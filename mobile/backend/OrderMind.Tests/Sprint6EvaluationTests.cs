using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Services;
using Xunit;

namespace OrderMind.Tests;

public sealed class Sprint6EvaluationTests
{
    private sealed class EchoValidJsonClient : ILlmClient
    {
        public Task<string> CompleteJsonAsync(
            string systemPrompt,
            string userPrompt,
            CancellationToken cancellationToken = default)
        {
            bool urgent = userPrompt.Contains("urgent", StringComparison.OrdinalIgnoreCase) ||
                          userPrompt.Contains("jaldi", StringComparison.OrdinalIgnoreCase);

            string json = $$"""
            {
              "customerName": "Test Store",
              "customerPhone": null,
              "isUrgent": {{urgent.ToString().ToLowerInvariant()}},
              "items": [
                {
                  "rawText": "1 item",
                  "name": "dalda ghee",
                  "quantity": 2,
                  "unit": "carton"
                }
              ]
            }
            """;
            return Task.FromResult(json);
        }
    }

    [Fact]
    public async Task Pipeline_Evaluates30SampleOrders_WithoutFailure()
    {
        var pipeline = new OrderParsingPipelineService(new EchoValidJsonClient());

        string[] samples =
        [
            "2 carton dalda ghee",
            "3 bag chini jaldi",
            "1 peti surf exel",
            "5 tapal danedar tea urgent",
            "4 kg national namak",
            "6 dabbe shan masala",
            "2 nestle everyday",
            "1 carton habib cooking oil",
            "3 dlda ghee urgent",
            "2 tapl tea jaldi",
            "4 surf xl",
            "5 ntnl namak",
            "2 shan msla",
            "1 nstle everyday",
            "3 habib oil",
            "2 carton dalda ghee, 1 bag chini",
            "urgent 4 carton dalda ghee",
            "jaldi 2 pack tapal tea",
            "5 carton dalda ghee for Al-Madina",
            "3 box shan masala for Bismillah",
            "1 carton surf excel 03001112233",
            "2 carton dalda ghee kal subah",
            "6 bottle oil urgent",
            "2 piece soap",
            "3 kg sugar",
            "4 carton tea",
            "1 bag flour",
            "2 carton ghee jaldi bhej dein",
            "5 pack tea for shop",
            "3 carton dalda ghee final check"
        ];

        Assert.Equal(30, samples.Length);

        int successCount = 0;
        foreach (string sample in samples)
        {
            var res = await pipeline.ParseAsync(sample);
            if (res.Success && res.Items.Count > 0)
            {
                successCount++;
            }
        }

        Assert.Equal(30, successCount);
    }
}