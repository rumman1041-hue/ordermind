// File: backend/OrderMind.Core/Entities/Customer.cs
// Owner: Mehreen
// One row = one shopkeeper who buys from the wholesaler.

namespace OrderMind.Core.Entities;

public class Customer
{
    public int Id { get; set; }

    // CHECK: same type as Rumman's BusinessId.
    public int BusinessId { get; set; }

    // Person's name, for example "Ahmed Raza".
    public string Name { get; set; } = string.Empty;

    // Shop name, for example "Raza General Store".
    public string? ShopName { get; set; }

    // Stored in one fixed format so lookups always match: 03001234567
    // (digits only, starting with 0, 11 digits). Convert +92 300 1234567 to this
    // before saving and before searching. Unique inside a business.
    public string Phone { get; set; } = string.Empty;

    public string? Address { get; set; }

    public string? Notes { get; set; }

    // NOTE: AreaId is added in week 6, after Rumman's Areas table exists.

    // Delete = set IsActive to false, so old orders keep their customer.
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
