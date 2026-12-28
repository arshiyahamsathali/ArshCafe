using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;                    // NEW
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;
using RestaurantManagement.Api.Services;

namespace RestaurantManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.AdminOrStaff)]                  // customers get their own endpoints later
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    // GET /api/orders?customerId=1&status=Pending
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll(
        [FromQuery] int? customerId,
        [FromQuery] OrderStatus? status)
    {
        // Admin sees everything; staff see only their own tables
        var list = await _orders.GetAllAsync(customerId, status, User.IsInRole(UserRoles.Staff) ? UserId : null);
        return Ok(list.Select(ToDto));
    }

    // GET /api/orders/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order is null || !await CanAccessAsync(order.TableNumber)) return NotFound();
        return Ok(ToDto(order));
    }

    // PATCH /api/orders/1/status
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<OrderDto>> UpdateStatus(int id, UpdateOrderStatusDto dto)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order is not null && !await CanAccessAsync(order.TableNumber)) return NotFound();

        var result = await _orders.UpdateStatusAsync(id, dto.Status);
        if (!result.Succeeded) return MapError(result.Error, result.Message);

        return Ok(ToDto(result.Value!));                                                // 200
    }

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<bool> CanAccessAsync(int? tableNumber)
        => !User.IsInRole(UserRoles.Staff) || await _orders.IsStaffTableAsync(tableNumber, UserId);

    // Service error → HTTP status code
    private ActionResult MapError(ServiceError error, string? message) => error switch
    {
        ServiceError.NotFound => NotFound(message),      // 404
        ServiceError.Invalid => BadRequest(message),     // 400
        ServiceError.Conflict => Conflict(message),      // 409
        _ => StatusCode(500, message)
    };

    private static OrderDto ToDto(Order o) => OrderMapper.ToDto(o);
}