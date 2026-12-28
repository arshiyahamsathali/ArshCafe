using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;
using RestaurantManagement.Api.Repositories;

namespace RestaurantManagement.Api.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;
    private readonly ICustomerRepository _customers;
    private readonly ILogger<OrderService> _logger;                          // NEW

    public OrderService(IOrderRepository orders, ICustomerRepository customers,
                        ILogger<OrderService> logger)                        // NEW
    {
        _orders = orders;
        _customers = customers;
        _logger = logger;                                                    // NEW
    }

    // staffId: only the orders from that staff member's tables
    public Task<List<Order>> GetAllAsync(int? customerId, OrderStatus? status, int? staffId = null)
        => _orders.GetAllAsync(customerId, status, staffId);

    public Task<bool> IsStaffTableAsync(int? tableNumber, int staffId)
        => _orders.IsStaffTableAsync(tableNumber, staffId);

    public Task<Order?> GetByIdAsync(int id)
        => _orders.GetByIdAsync(id);

    public async Task<ServiceResult<Order>> PlaceOrderAsync(CreateOrderDto dto)
    {
        // Rule 1: at least one item
        if (dto.Items is null || dto.Items.Count == 0)
            return ServiceResult<Order>.Fail(ServiceError.Invalid, "An order must contain at least one item.");

        // Rule 2: quantities must be positive
        if (dto.Items.Any(i => i.Quantity <= 0))
            return ServiceResult<Order>.Fail(ServiceError.Invalid, "Quantity must be at least 1 for every item.");

        // Rule 3: customer must exist
        var customer = await _customers.GetByIdAsync(dto.CustomerId);
        if (customer is null)
            return ServiceResult<Order>.Fail(ServiceError.Invalid, $"Customer {dto.CustomerId} does not exist.");

        // Merge duplicate lines (the same menu item listed twice)
        var lines = dto.Items
            .GroupBy(i => i.MenuItemId)
            .Select(g => new { MenuItemId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        // Rule 4: every menu item must exist
        var menuItems = await _orders.GetMenuItemsByIdsAsync(lines.Select(l => l.MenuItemId));
        var missing = lines.Select(l => l.MenuItemId).Except(menuItems.Select(m => m.Id)).ToList();
        if (missing.Count > 0)
            return ServiceResult<Order>.Fail(ServiceError.Invalid,
                $"Menu item(s) not found: {string.Join(", ", missing)}.");

        // Rule 5: every menu item must be available
        var unavailable = menuItems.Where(m => !m.IsAvailable).Select(m => m.Name).ToList();
        if (unavailable.Count > 0)
        {
            _logger.LogWarning("Order refused for customer {CustomerId}: unavailable items {Items}",
                dto.CustomerId, unavailable);                                // NEW

            return ServiceResult<Order>.Fail(ServiceError.Conflict,
                $"Currently unavailable: {string.Join(", ", unavailable)}.");
        }

        // Build the order. Prices come from the database (snapshot), the total is computed here.
        var order = new Order
        {
            Customer = customer,
            TableNumber = dto.TableNumber,
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow
        };

        foreach (var line in lines)
        {
            var menuItem = menuItems.First(m => m.Id == line.MenuItemId);
            order.Items.Add(new OrderItem
            {
                MenuItem = menuItem,
                Quantity = line.Quantity,
                UnitPrice = menuItem.Price
            });
        }

        order.TotalAmount = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        // ===== Transaction: both saves succeed together, or neither does =====
        await using var transaction = await _orders.BeginTransactionAsync();

        _orders.Add(order);
        await _orders.SaveChangesAsync();

        order.OrderNumber = $"ORD-{order.Id:D5}";
        await _orders.SaveChangesAsync();

        await transaction.CommitAsync();

        _logger.LogInformation("Order {OrderNumber} placed for customer {CustomerId}, total {Total}",
            order.OrderNumber, order.CustomerId, order.TotalAmount);         // NEW

        return ServiceResult<Order>.Ok(order);
    }

    public async Task<ServiceResult<Order>> UpdateStatusAsync(int id, OrderStatus newStatus)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order is null)
            return ServiceResult<Order>.Fail(ServiceError.NotFound, $"Order {id} not found.");

        if (!IsValidTransition(order.Status, newStatus))
            return ServiceResult<Order>.Fail(ServiceError.Conflict,
                $"Cannot change an order from {order.Status} to {newStatus}.");

        var oldStatus = order.Status;                                        // NEW
        order.Status = newStatus;
        await _orders.SaveChangesAsync();

        _logger.LogInformation("Order {OrderNumber} changed from {OldStatus} to {NewStatus}",
            order.OrderNumber, oldStatus, newStatus);                        // NEW

        return ServiceResult<Order>.Ok(order);
    }

    private static bool IsValidTransition(OrderStatus from, OrderStatus to) => (from, to) switch
    {
        (OrderStatus.Pending, OrderStatus.Preparing) => true,
        (OrderStatus.Pending, OrderStatus.Cancelled) => true,
        (OrderStatus.Preparing, OrderStatus.Completed) => true,
        (OrderStatus.Preparing, OrderStatus.Cancelled) => true,
        _ => false
    };
}