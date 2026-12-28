using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;
using RestaurantManagement.Api.Services;

namespace RestaurantManagement.Api.Controllers;

// Customer-only endpoints. Kept separate from OrdersController (Admin/Staff) because a
// class-level [Authorize(Roles = ...)] cannot be loosened by an action-level attribute.
[ApiController]
[Route("api/my-orders")]
[Authorize(Roles = UserRoles.Customer)]
public class MyOrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public MyOrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    // GET /api/my-orders  → only MY orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetMine()
    {
        if (!TryGetCustomerId(out var customerId)) return Forbid();

        var list = await _orders.GetAllAsync(customerId, null);
        return Ok(list.Select(OrderMapper.ToDto));
    }

    // POST /api/my-orders  → place an order for ME
    [HttpPost]
    public async Task<ActionResult<OrderDto>> PlaceMine(PlaceMyOrderDto dto)
    {
        if (!TryGetCustomerId(out var customerId)) return Forbid();

        var result = await _orders.PlaceOrderAsync(new CreateOrderDto
        {
            CustomerId = customerId,      // from the token, never from the request body
            TableNumber = dto.TableNumber,
            Items = dto.Items
        });

        if (!result.Succeeded)
        {
            return result.Error switch
            {
                ServiceError.NotFound => NotFound(result.Message),
                ServiceError.Invalid => BadRequest(result.Message),
                ServiceError.Conflict => Conflict(result.Message),
                _ => StatusCode(500, result.Message)
            };
        }

        return StatusCode(StatusCodes.Status201Created, OrderMapper.ToDto(result.Value!));
    }

    private bool TryGetCustomerId(out int customerId)
    {
        var claim = User.FindFirst("customerId")?.Value;
        return int.TryParse(claim, out customerId);
    }
}
