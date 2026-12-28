using Microsoft.AspNetCore.Authorization;                    // NEW
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;
using RestaurantManagement.Api.Repositories;

namespace RestaurantManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.AdminOrStaff)]                  // customers must not see other customers
public class CustomersController : ControllerBase
{
    private readonly ICustomerRepository _customers;

    public CustomersController(ICustomerRepository customers)
    {
        _customers = customers;
    }

    // GET /api/customers?search=asha
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll([FromQuery] string? search)
    {
        var list = await _customers.GetAllAsync(search);
        return Ok(list.Select(ToDto));
    }

    // GET /api/customers/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> GetById(int id)
    {
        var customer = await _customers.GetByIdAsync(id);
        if (customer is null) return NotFound();
        return Ok(ToDto(customer));
    }

    // POST /api/customers
    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CreateCustomerDto dto)
    {
        var phone = dto.Phone.Trim();

        if (await _customers.PhoneExistsAsync(phone))
            return Conflict($"A customer with phone {phone} already exists.");        // 409

        var customer = new Customer { Name = dto.Name.Trim(), Phone = phone, Email = dto.Email };
        await _customers.AddAsync(customer);

        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, ToDto(customer));   // 201
    }

    // PUT /api/customers/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCustomerDto dto)
    {
        var customer = await _customers.GetByIdAsync(id);
        if (customer is null) return NotFound();                                       // 404

        var phone = dto.Phone.Trim();
        if (await _customers.PhoneExistsAsync(phone, excludeId: id))
            return Conflict($"A customer with phone {phone} already exists.");        // 409

        customer.Name = dto.Name.Trim();
        customer.Phone = phone;
        customer.Email = dto.Email;
        await _customers.CopyToLoginAsync(customer);

        await _customers.SaveChangesAsync();
        return NoContent();                                                            // 204
    }

    // DELETE /api/customers/1
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "CanDeleteRecords")]                 // NEW
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await _customers.GetByIdAsync(id);
        if (customer is null) return NotFound();                                       // 404

        if (await _customers.HasOrdersAsync(id))
            return Conflict("This customer has orders and cannot be deleted.");        // 409

        await _customers.RemoveAsync(customer);
        return NoContent();                                                            // 204
    }

    private static CustomerDto ToDto(Customer c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Phone = c.Phone,
        Email = c.Email
    };
}