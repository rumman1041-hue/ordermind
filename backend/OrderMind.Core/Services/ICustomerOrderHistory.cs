// File: backend/OrderMind.Core/Services/ICustomerOrderHistory.cs
// Owner: Mehreen (interface) / Abeera (real implementation, once the Orders table exists)
// The customers module needs a customer's past orders, but the Orders table belongs to Abeera.
// So customers only depend on THIS interface. Until Abeera's class exists, a stand-in
// (NoOrderHistory) returns an empty list. When hers is ready, only one line in
// CustomersModule changes.

using OrderMind.Core.DTOs.Customers;

namespace OrderMind.Core.Services;

public interface ICustomerOrderHistory
{
    Task<CustomerOrderSummaryDto[]> GetOrdersAsync(int businessId, int customerId);
}
