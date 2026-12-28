using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;                    // NEW
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;
using RestaurantManagement.Api.Services;

namespace RestaurantManagement.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/menuitems")]
[Route("api/v{version:apiVersion}/menuitems")]
[Authorize(Roles = UserRoles.Admin)]                         // NEW
public class MenuItemsController : ControllerBase
{
    private readonly IMenuItemService _menuItems;
    private readonly ICategoryService _categories;

    public MenuItemsController(IMenuItemService menuItems, ICategoryService categories)
    {
        _menuItems = menuItems;
        _categories = categories;
    }

    // GET /api/menuitems?categoryId=1&isAvailable=true
    [HttpGet]
    [AllowAnonymous]                                         // NEW
    public async Task<ActionResult<IEnumerable<MenuItemDto>>> GetAll(
        [FromQuery] int? categoryId,
        [FromQuery] bool? isAvailable)
    {
        var items = await _menuItems.GetAllAsync(categoryId, isAvailable);
        return Ok(items.Select(ToDto));
    }

    // GET /api/menuitems/1
    [HttpGet("{id:int}")]
    [AllowAnonymous]                                         // NEW
    public async Task<ActionResult<MenuItemDto>> GetById(int id)
    {
        var item = await _menuItems.GetByIdAsync(id);
        if (item is null) return NotFound();
        return Ok(ToDto(item));
    }

    // POST /api/menuitems
    [HttpPost]
    public async Task<ActionResult<MenuItemDto>> Create(CreateMenuItemDto dto)
    {
        var category = await _categories.GetByIdAsync(dto.CategoryId);
        if (category is null) return BadRequest($"Category {dto.CategoryId} does not exist.");

        var item = new MenuItem
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            IsAvailable = dto.IsAvailable,
            Category = category
        };

        await _menuItems.AddAsync(item);

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, ToDto(item));
    }

    // PUT /api/menuitems/1  (replace everything)
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMenuItemDto dto)
    {
        var item = await _menuItems.GetByIdAsync(id);
        if (item is null) return NotFound();

        var category = await _categories.GetByIdAsync(dto.CategoryId);
        if (category is null) return BadRequest($"Category {dto.CategoryId} does not exist.");

        item.Name = dto.Name;
        item.Description = dto.Description;
        item.Price = dto.Price;
        item.IsAvailable = dto.IsAvailable;
        item.Category = category;

        _menuItems.SetOriginalRowVersion(item, dto.RowVersion!);   // Phase 8
        await _menuItems.SaveChangesAsync();
        return NoContent();
    }

    // PATCH /api/menuitems/1  (change only what was sent)
    [HttpPatch("{id:int}")]
    public async Task<ActionResult<MenuItemDto>> Patch(int id, PatchMenuItemDto dto)
    {
        var item = await _menuItems.GetByIdAsync(id);
        if (item is null) return NotFound();

        if (dto.CategoryId.HasValue)
        {
            var category = await _categories.GetByIdAsync(dto.CategoryId.Value);
            if (category is null) return BadRequest($"Category {dto.CategoryId} does not exist.");
            item.Category = category;
        }

        if (dto.Name is not null) item.Name = dto.Name;
        if (dto.Description is not null) item.Description = dto.Description;
        if (dto.Price.HasValue) item.Price = dto.Price.Value;
        if (dto.IsAvailable.HasValue) item.IsAvailable = dto.IsAvailable.Value;

        await _menuItems.SaveChangesAsync();
        return Ok(ToDto(item));
    }

    // DELETE /api/menuitems/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await _menuItems.RemoveAsync(id) ? NoContent() : NotFound();
    }

    private static MenuItemDto ToDto(MenuItem m) => new()
    {
        Id = m.Id,
        Name = m.Name,
        Description = m.Description,
        Price = m.Price,
        IsAvailable = m.IsAvailable,
        CategoryId = m.CategoryId,
        CategoryName = m.Category?.Name ?? "",
        RowVersion = m.RowVersion
    };
}