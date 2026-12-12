// File: backend/OrderMind.Core/Services/ICustomerService.cs
// Owner: Mehreen

using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Customers;

namespace OrderMind.Core.Services;

public interface ICustomerService
{
    // search: a full phone number (exact, through the HashTable), part of a phone (3+ digits),
    //         or part of the name / shop name. Results are in name order.
    Task<PagedResult<CustomerDto>> ListAsync(string? search, int page, int pageSize);

    Task<CustomerDto> GetAsync(int id);
    Task<CustomerDto> CreateAsync(CustomerRequest request);
    Task<CustomerDto> UpdateAsync(int id, CustomerRequest request);
    Task DeleteAsync(int id);

    // For Momina's AI matching: "who sent this WhatsApp order?". Null if not found.
    Task<CustomerDto?> FindByPhoneAsync(string phone);

    // Past orders + total spent (empty until the Orders module exists).
    Task<CustomerHistoryDto> GetHistoryAsync(int id);
}
