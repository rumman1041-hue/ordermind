// File: backend/OrderMind.Infrastructure/Customers/NoOrderHistory.cs
// Owner: Mehreen
// TEMPORARY stand-in: there is no Orders table yet, so every customer has no orders.
// Replace the registration in CustomersModule with Abeera's class when Orders exists.

using OrderMind.Core.DTOs.Customers;
using OrderMind.Core.Services;

namespace OrderMind.Infrastructure.Customers;

public class NoOrderHistory : ICustomerOrderHistory
{
    public Task<CustomerOrderSummaryDto[]> GetOrdersAsync(int businessId, int customerId)
    {
        return Task.FromResult(Array.Empty<CustomerOrderSummaryDto>());
    }
}
