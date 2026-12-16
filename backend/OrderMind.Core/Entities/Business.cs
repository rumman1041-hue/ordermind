namespace OrderMind.Core.Entities;

/// <summary>One shop / wholesaler. Every other table points back to it through BusinessId.</summary>
public class Business
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Area> Areas { get; set; } = new List<Area>();
}
