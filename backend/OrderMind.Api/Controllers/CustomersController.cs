// File: backend/OrderMind.Api/Controllers/CustomersController.cs
// Owner: Mehreen

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Customers;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customers;

    public CustomersController(ICustomerService customers)
    {
        _customers = customers;
    }

    // GET /api/customers?search=ahmed&page=1&pageSize=20
    [HttpGet]
    public async Task<ActionResult<PagedResult<CustomerDto>>> List(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return Ok(await _customers.ListAsync(search, page, pageSize));
    }

    // GET /api/customers/lookup?phone=+923001234567   (for Momina's AI matching)
    [HttpGet("lookup")]
    public async Task<ActionResult<CustomerDto>> LookupByPhone([FromQuery] string? phone)
    {
        CustomerDto? customer = await _customers.FindByPhoneAsync(phone ?? "");
        if (customer == null)
            throw new NotFoundException("No customer has this phone number.");
        return Ok(customer);
    }

    // GET /api/customers/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> Get(int id)
    {
        return Ok(await _customers.GetAsync(id));
    }

    // GET /api/customers/5/orders
    [HttpGet("{id:int}/orders")]
    public async Task<ActionResult<CustomerHistoryDto>> History(int id)
    {
        return Ok(await _customers.GetHistoryAsync(id));
    }

    // POST /api/customers
    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CustomerRequest request)
    {
        CustomerDto created = await _customers.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    // PUT /api/customers/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CustomerDto>> Update(int id, [FromBody] CustomerRequest request)
    {
        return Ok(await _customers.UpdateAsync(id, request));
    }

    // DELETE /api/customers/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _customers.DeleteAsync(id);
        return NoContent();
    }
}
