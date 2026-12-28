using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;
using RestaurantManagement.Api.Repositories;

namespace RestaurantManagement.Api.Controllers;

// A customer's own details. The customer id comes from the token, never from the request.
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Customer)]
public class ProfileController : ControllerBase
{
    private readonly ICustomerRepository _customers;

    public ProfileController(ICustomerRepository customers) => _customers = customers;

    // GET /api/profile
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> Get()
    {
        var customer = await GetMineAsync();
        if (customer is null) return NotFound();

        return Ok(new ProfileDto
        {
            Username = User.Identity?.Name ?? "",
            FullName = customer.Name,
            Phone = customer.Phone,
            Email = customer.Email
        });
    }

    // PUT /api/profile
    [HttpPut]
    public async Task<IActionResult> Update(UpdateProfileDto dto)
    {
        var customer = await GetMineAsync();
        if (customer is null) return NotFound();

        var phone = dto.Phone.Trim();
        if (await _customers.PhoneExistsAsync(phone, excludeId: customer.Id))
            return Problem(statusCode: StatusCodes.Status409Conflict,
                           detail: "Another customer already uses this phone number.");

        customer.Name = dto.FullName.Trim();
        customer.Phone = phone;
        customer.Email = dto.Email;
        await _customers.CopyToLoginAsync(customer);
        await _customers.SaveChangesAsync();

        return NoContent();
    }

    private async Task<Customer?> GetMineAsync()
        => int.TryParse(User.FindFirst("customerId")?.Value, out var id)
            ? await _customers.GetByIdAsync(id)
            : null;
}
