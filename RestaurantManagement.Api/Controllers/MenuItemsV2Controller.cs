using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Api.Services;

namespace RestaurantManagement.Api.Controllers;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/menuitems")]
public class MenuItemsV2Controller : ControllerBase
{
    private readonly IMenuItemService _menuItems;

    public MenuItemsV2Controller(IMenuItemService menuItems)
    {
        _menuItems = menuItems;
    }

    // GET /api/v2/menuitems?categoryId=1&isAvailable=true&search=pan&page=1&pageSize=10
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? categoryId, [FromQuery] bool? isAvailable,
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50;      // never return huge pages

        var (items, total) = await _menuItems.GetPagedAsync(categoryId, isAvailable, search, page, pageSize);

        var result = items.Select(i => new
        {
            i.Id,
            i.Name,
            i.Price,
            DisplayPrice = $"INR {i.Price:0.00}",
            Category = i.Category?.Name,
            i.IsAvailable
        }).ToList();

        // v2 wraps the list in an envelope instead of returning a bare array
        return Ok(new
        {
            version = "2.0",
            page,
            pageSize,
            totalCount = total,
            totalPages = (int)Math.Ceiling(total / (double)pageSize),
            count = result.Count,
            items = result
        });
    }
}
