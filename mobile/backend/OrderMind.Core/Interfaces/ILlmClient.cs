namespace OrderMind.Core.Interfaces;

public interface ILlmClient
{
    Task<string> CompleteJsonAsync(
        string systemPrompt,
        string userText,
        CancellationToken cancellationToken = default);
}