// File: backend/OrderMind.Api/Controllers/CustomersController.cs
// Owner: Mehreen
// UPDATED in Sprint 5: /// comments + response types for Swagger.

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Customers;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

/// <summary>Customers: the shopkeepers who buy from the wholesaler.</summary>
[ApiController]
[Route("api/customers")]
[Produces("application/json")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customers;

    public CustomersController(ICustomerService customers)
    {
        _customers = customers;
    }

    /// <summary>List customers in name order, with search and paging.</summary>
    /// <remarks>
    /// A full mobile number in any format is found exactly (hash table on phone).
    /// Otherwise the text is matched against name, shop name, or part of the phone (3+ digits).
    ///
    /// Sample requests:
    ///
    ///     GET /api/customers?search=khan
    ///     GET /api/customers?search=%2B92%20300%201234567
    ///
    /// </remarks>
    /// <param name="search">Name, shop name, part of a phone, or a full phone number.</param>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Items per page, 1 to 100.</param>
    /// <response code="200">One page of customers, with the total count.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<CustomerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<CustomerDto>>> List(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return Ok(await _customers.ListAsync(search, page, pageSize));
    }

    /// <summary>Find one customer by phone number (for AI order matching).</summary>
    /// <remarks>
    /// Any format works: +92 300 1234567, 0300-1234567, 923001234567, 3001234567.
    ///
    /// Sample request:
    ///
    ///     GET /api/customers/lookup?phone=0321-7654321
    ///
    /// </remarks>
    /// <param name="phone">Pakistani mobile number in any common format.</param>
    /// <response code="200">The customer with this phone.</response>
    /// <response code="404">No customer has this phone number.</response>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerDto>> LookupByPhone([FromQuery] string? phone)
    {
        CustomerDto? customer = await _customers.FindByPhoneAsync(phone ?? "");
        if (customer == null)
            throw new NotFoundException("No customer has this phone number.");
        return Ok(customer);
    }

    /// <summary>Get one customer.</summary>
    /// <response code="200">The customer.</response>
    /// <response code="404">No active customer with this id in your business.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerDto>> Get(int id)
    {
        return Ok(await _customers.GetAsync(id));
    }

    /// <summary>A customer's orders, order count and total spent.</summary>
    /// <remarks>Empty until the Orders module provides the order history.</remarks>
    /// <response code="200">Order count, total spent and the orders.</response>
    /// <response code="404">No active customer with this id in your business.</response>
    [HttpGet("{id:int}/orders")]
    [ProducesResponseType(typeof(CustomerHistoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerHistoryDto>> History(int id)
    {
        return Ok(await _customers.GetHistoryAsync(id));
    }

    /// <summary>Add a customer.</summary>
    /// <remarks>
    /// The phone is saved as 03XXXXXXXXX. If a DELETED customer had this phone,
    /// that customer is restored with the new details (same id, old orders linked again).
    ///
    /// Sample request:
    ///
    ///     POST /api/customers
    ///     {
    ///       "name": "Ahmed Raza",
    ///       "shopName": "Raza General Store",
    ///       "phone": "+92 300 1234567",
    ///       "address": "Shop 12, Liberty Market, Lahore",
    ///       "notes": "Pays weekly"
    ///     }
    ///
    /// </remarks>
    /// <response code="201">The new (or restored) customer.</response>
    /// <response code="400">Invalid input, e.g. empty name, not a mobile number, or a phone another customer has.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CustomerRequest request)
    {
        CustomerDto created = await _customers.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>Edit a customer.</summary>
    /// <remarks>
    /// Send every field; missing ones count as empty.
    ///
    /// Sample request:
    ///
    ///     PUT /api/customers/3
    ///     {
    ///       "name": "Sana Traders",
    ///       "phone": "0333-9876543",
    ///       "address": "Anarkali, Lahore",
    ///       "notes": "Pays weekly"
    ///     }
    ///
    /// </remarks>
    /// <response code="200">The updated customer.</response>
    /// <response code="400">Invalid input, or the phone belongs to another customer.</response>
    /// <response code="404">No active customer with this id in your business.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerDto>> Update(int id, [FromBody] CustomerRequest request)
    {
        return Ok(await _customers.UpdateAsync(id, request));
    }

    /// <summary>Delete a customer (soft delete).</summary>
    /// <remarks>The customer is hidden from lists; old orders still show them.</remarks>
    /// <response code="204">Deleted.</response>
    /// <response code="404">No active customer with this id in your business.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _customers.DeleteAsync(id);
        return NoContent();
    }
}
