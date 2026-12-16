namespace OrderMind.Core.Dtos;

/// <summary>Shared list format for the whole API: { items, total, page }.</summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int Total { get; set; }
    public int Page { get; set; } = 1;
}
