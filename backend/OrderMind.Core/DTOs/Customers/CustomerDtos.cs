// File: backend/OrderMind.Core/DTOs/Customers/CustomerDtos.cs
// Owner: Mehreen

namespace OrderMind.Core.DTOs.Customers;

// What the API sends back for one customer.
public record CustomerDto(
    int Id,
    string Name,
    string? ShopName,
    string Phone,           // always 03XXXXXXXXX
    string? Address,
    string? Notes,
    DateTime CreatedAt,
    DateTime UpdatedAt);

// What the phone sends to create OR edit a customer (same fields for both).
public record CustomerRequest(
    string? Name,
    string? ShopName,
    string? Phone,          // any format: +92 300 1234567, 0300-1234567, ...
    string? Address,
    string? Notes);

// One past order, as shown on the customer detail screen.
public record CustomerOrderSummaryDto(
    int OrderId,
    DateTime CreatedAt,
    string Status,
    decimal Total);

// GET /api/customers/{id}/orders
public record CustomerHistoryDto(
    int CustomerId,
    int OrderCount,
    decimal TotalSpent,
    CustomerOrderSummaryDto[] Orders);
