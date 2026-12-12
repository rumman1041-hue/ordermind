// File: backend/OrderMind.Infrastructure/Customers/CustomerService.cs
// Owner: Mehreen
// Customers: list + search, get, create, update, soft delete, lookup by phone, order history.

using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Customers;
using OrderMind.Core.Entities;
using OrderMind.Core.Services;
using OrderMind.Dsa;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure.Customers;

public class CustomerService : ICustomerService
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    private static readonly IComparer<Customer> ByName =
        Comparer<Customer>.Create((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));

    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;
    private readonly ICustomerOrderHistory _history;

    public CustomerService(AppDbContext db, ICurrentUser user, ICustomerOrderHistory history)
    {
        _db = db;
        _user = user;
        _history = history;
    }

    // ======================= LIST + SEARCH =======================
    public async Task<PagedResult<CustomerDto>> ListAsync(string? search, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = DefaultPageSize;
        if (pageSize > MaxPageSize) pageSize = MaxPageSize;

        Customer[] customers = await _db.Customers
            .AsNoTracking()
            .Where(c => c.BusinessId == _user.BusinessId && c.IsActive)
            .ToArrayAsync();

        Customer[] result = string.IsNullOrWhiteSpace(search)
            ? Sorting.MergeSort(customers, ByName)
            : Search(customers, search);

        int total = result.Length;
        int start = (page - 1) * pageSize;
        int count = Math.Max(0, Math.Min(pageSize, total - start));

        CustomerDto[] items = new CustomerDto[count];
        for (int i = 0; i < count; i++)
            items[i] = ToDto(result[start + i]);

        return new PagedResult<CustomerDto>(items, total, page);
    }

    private static Customer[] Search(Customer[] customers, string text)
    {
        // 1. A FULL phone number: exact lookup through the HashTable (phone -> customer).
        //    Phones are unique inside a business, so every key appears once.
        string? phone = PhoneNumber.Normalize(text);
        if (phone != null)
        {
            var byPhone = new HashTable<string, Customer>(Math.Max(8, customers.Length * 2));
            foreach (Customer c in customers)
                byPhone.Add(c.Phone, c);

            return byPhone.TryGet(phone, out Customer found)
                ? new[] { found }
                : Array.Empty<Customer>();
        }

        // 2. Otherwise: linear search on name, shop name, or part of the phone (3+ digits).
        string key = text.Trim().ToLowerInvariant();
        string digits = PhoneNumber.DigitsOnly(text);

        Customer[] matches = Searching.LinearSearchAll(customers, c =>
            c.Name.ToLowerInvariant().Contains(key) ||
            (c.ShopName != null && c.ShopName.ToLowerInvariant().Contains(key)) ||
            (digits.Length >= 3 && c.Phone.Contains(digits)));

        return Sorting.MergeSort(matches, ByName);
    }

    // ======================= GET ONE =======================
    public async Task<CustomerDto> GetAsync(int id)
    {
        return ToDto(await FindAsync(id, tracked: false));
    }

    // ======================= CREATE =======================
    public async Task<CustomerDto> CreateAsync(CustomerRequest request)
    {
        var errors = Validate(request, out string? phone);
        if (errors.Count > 0)
            throw new ValidationFailedException("Invalid customer.", errors);

        // Is this phone already used in this business (including deleted customers)?
        Customer? existing = await _db.Customers
            .FirstOrDefaultAsync(c => c.BusinessId == _user.BusinessId && c.Phone == phone);

        DateTime now = DateTime.UtcNow;

        if (existing != null && existing.IsActive)
        {
            throw new ValidationFailedException("Invalid customer.", new Dictionary<string, string[]>
            {
                ["phone"] = new[] { $"{existing.Name} already has this phone number." }
            });
        }

        if (existing != null)
        {
            // A DELETED customer had this phone: bring them back with the new details,
            // so their old orders are linked again.
            Apply(existing, request, phone!);
            existing.IsActive = true;
            existing.UpdatedAt = now;
            await _db.SaveChangesAsync();
            return ToDto(existing);
        }

        var customer = new Customer
        {
            BusinessId = _user.BusinessId,
            CreatedAt = now,
            UpdatedAt = now
        };
        Apply(customer, request, phone!);

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
        return ToDto(customer);
    }

    // ======================= UPDATE =======================
    public async Task<CustomerDto> UpdateAsync(int id, CustomerRequest request)
    {
        Customer customer = await FindAsync(id, tracked: true);

        var errors = Validate(request, out string? phone);
        if (phone != null && await _db.Customers.AnyAsync(c =>
                c.BusinessId == _user.BusinessId && c.Phone == phone && c.Id != id))
        {
            errors["phone"] = new[] { "This phone number belongs to another customer (maybe a deleted one)." };
        }
        if (errors.Count > 0)
            throw new ValidationFailedException("Invalid customer.", errors);

        Apply(customer, request, phone!);
        customer.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return ToDto(customer);
    }

    // ======================= DELETE (soft) =======================
    public async Task DeleteAsync(int id)
    {
        Customer customer = await FindAsync(id, tracked: true);
        customer.IsActive = false;
        customer.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    // ======================= LOOKUP BY PHONE (for Momina) =======================
    public async Task<CustomerDto?> FindByPhoneAsync(string phone)
    {
        string? cleaned = PhoneNumber.Normalize(phone);
        if (cleaned == null)
            return null;

        // Uses the database's unique index on (BusinessId, Phone): one fast lookup.
        Customer? customer = await _db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.BusinessId == _user.BusinessId && c.Phone == cleaned && c.IsActive);

        return customer == null ? null : ToDto(customer);
    }

    // ======================= ORDER HISTORY =======================
    public async Task<CustomerHistoryDto> GetHistoryAsync(int id)
    {
        await FindAsync(id, tracked: false);   // 404 if the customer does not exist

        CustomerOrderSummaryDto[] orders = await _history.GetOrdersAsync(_user.BusinessId, id);

        decimal totalSpent = 0;
        foreach (CustomerOrderSummaryDto order in orders)
            totalSpent += order.Total;

        return new CustomerHistoryDto(id, orders.Length, totalSpent, orders);
    }

    // ======================= HELPERS =======================
    private async Task<Customer> FindAsync(int id, bool tracked)
    {
        IQueryable<Customer> query = _db.Customers;
        if (!tracked)
            query = query.AsNoTracking();

        Customer? customer = await query.FirstOrDefaultAsync(
            c => c.Id == id && c.BusinessId == _user.BusinessId && c.IsActive);

        return customer ?? throw new NotFoundException($"Customer {id} was not found.");
    }

    private static Dictionary<string, string[]> Validate(CustomerRequest r, out string? phone)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(r.Name))
            errors["name"] = new[] { "Name is required." };
        else if (r.Name.Trim().Length > 120)
            errors["name"] = new[] { "Name must be 120 characters or fewer." };

        phone = PhoneNumber.Normalize(r.Phone);
        if (string.IsNullOrWhiteSpace(r.Phone))
            errors["phone"] = new[] { "Phone is required." };
        else if (phone == null)
            errors["phone"] = new[] { "Enter a Pakistani mobile number, e.g. 0300 1234567." };

        if (r.ShopName != null && r.ShopName.Trim().Length > 150)
            errors["shopName"] = new[] { "Shop name must be 150 characters or fewer." };
        if (r.Address != null && r.Address.Trim().Length > 300)
            errors["address"] = new[] { "Address must be 300 characters or fewer." };
        if (r.Notes != null && r.Notes.Trim().Length > 500)
            errors["notes"] = new[] { "Notes must be 500 characters or fewer." };

        return errors;
    }

    private static void Apply(Customer c, CustomerRequest r, string phone)
    {
        c.Name = r.Name!.Trim();
        c.ShopName = Clean(r.ShopName);
        c.Phone = phone;
        c.Address = Clean(r.Address);
        c.Notes = Clean(r.Notes);
    }

    private static string? Clean(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static DateTime Utc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

    private static CustomerDto ToDto(Customer c) => new(
        c.Id, c.Name, c.ShopName, c.Phone, c.Address, c.Notes, Utc(c.CreatedAt), Utc(c.UpdatedAt));
}
