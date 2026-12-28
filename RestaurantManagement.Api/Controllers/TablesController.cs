using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Api.Data;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Controllers;

// Admin only: give each group of 3 tables to one staff member
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class TablesController : ControllerBase
{
    private const int GroupSize = 3;

    private readonly RestaurantDbContext _db;

    public TablesController(RestaurantDbContext db) => _db = db;

    // GET /api/tables
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TableGroupDto>>> GetAll()
    {
        var tables = await _db.CafeTables.AsNoTracking().OrderBy(t => t.Id).ToListAsync();

        return Ok(tables.Chunk(GroupSize).Select(group => new TableGroupDto
        {
            FirstTable = group[0].Id,
            LastTable = group[^1].Id,
            StaffId = group[0].StaffId
        }));
    }

    // PUT /api/tables/4  (assigns the group that starts at table 4, so tables 4 to 6)
    [HttpPut("{firstTable:int}")]
    public async Task<IActionResult> Assign(int firstTable, AssignTablesDto dto)
    {
        if ((firstTable - 1) % GroupSize != 0) return NotFound();

        var tables = await _db.CafeTables
            .Where(t => t.Id >= firstTable && t.Id < firstTable + GroupSize)
            .ToListAsync();
        if (tables.Count == 0) return NotFound();

        if (dto.StaffId is not null && !await _db.Users.AnyAsync(u =>
                u.Id == dto.StaffId && u.Role == UserRoles.Staff && !u.IsPending))
            return BadRequest("Choose an approved staff member.");

        foreach (var table in tables) table.StaffId = dto.StaffId;

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
