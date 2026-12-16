namespace OrderMind.Core.Dtos;

/// <summary>Shared error format for the whole API: { "error": "message", "details": {} }.</summary>
public class ErrorResponse
{
    public string Error { get; set; } = string.Empty;
    public Dictionary<string, string[]> Details { get; set; } = new();
}
