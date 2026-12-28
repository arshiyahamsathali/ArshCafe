using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Services;

namespace RestaurantManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categories;

    public CategoriesController(ICategoryService categories)
    {
        _categories = categories;
    }

    // GET /api/categories
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
    {
        var list = await _categories.GetAllAsync();
        return Ok(list.Select(c => new CategoryDto { Id = c.Id, Name = c.Name }));
    }

    // GET /api/categories/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        var c = await _categories.GetByIdAsync(id);
        if (c is null) return NotFound();
        return Ok(new CategoryDto { Id = c.Id, Name = c.Name });
    }
}
