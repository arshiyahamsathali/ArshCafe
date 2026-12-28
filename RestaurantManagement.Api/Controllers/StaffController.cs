using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;
using RestaurantManagement.Api.Repositories;

namespace RestaurantManagement.Api.Controllers;

// Admin only: see the staff, approve or reject new sign-ups
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class StaffController : ControllerBase
{
    private readonly IUserRepository _users;

    public StaffController(IUserRepository users) => _users = users;

    // GET /api/staff
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StaffDto>>> GetAll()
    {
        var list = await _users.GetStaffAsync();
        return Ok(list.Select(u => new StaffDto
        {
            Id = u.Id,
            Username = u.Username,
            FullName = u.FullName,
            Phone = u.Phone,
            Email = u.Email,
            IsPending = u.IsPending
        }));
    }

    // POST /api/staff/5/approve
    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null || user.Role != UserRoles.Staff) return NotFound();

        user.IsPending = false;
        await _users.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/staff/5  (reject a sign-up that is still pending)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Reject(int id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null || user.Role != UserRoles.Staff) return NotFound();
        if (!user.IsPending) return Conflict("Only pending sign-ups can be rejected.");

        await _users.RemoveAsync(user);
        return NoContent();
    }
}
