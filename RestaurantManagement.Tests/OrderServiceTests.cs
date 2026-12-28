using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;
using RestaurantManagement.Api.Repositories;
using RestaurantManagement.Api.Services;

namespace RestaurantManagement.Tests;

public class OrderServiceTests
{
    // Fake repositories: no real database is used in these tests.
    private readonly Mock<IOrderRepository> _orders = new();
    private readonly Mock<ICustomerRepository> _customers = new();
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _service = new OrderService(_orders.Object, _customers.Object,
                                    NullLogger<OrderService>.Instance);
    }

    [Fact]
    public async Task PlaceOrder_WithNoItems_ReturnsInvalid()
    {
        var dto = new CreateOrderDto { CustomerId = 1, Items = new() };

        var result = await _service.PlaceOrderAsync(dto);

        Assert.False(result.Succeeded);
        Assert.Equal(ServiceError.Invalid, result.Error);
    }

    [Fact]
    public async Task PlaceOrder_WithZeroQuantity_ReturnsInvalid()
    {
        var dto = new CreateOrderDto
        {
            CustomerId = 1,
            Items = new() { new CreateOrderItemDto { MenuItemId = 1, Quantity = 0 } }
        };

        var result = await _service.PlaceOrderAsync(dto);

        Assert.Equal(ServiceError.Invalid, result.Error);
    }

    [Fact]
    public async Task UpdateStatus_WhenOrderMissing_ReturnsNotFound()
    {
        _orders.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Order?)null);

        var result = await _service.UpdateStatusAsync(99, OrderStatus.Preparing);

        Assert.Equal(ServiceError.NotFound, result.Error);
    }

    [Fact]
    public async Task UpdateStatus_CompletedToPending_ReturnsConflict()
    {
        _orders.Setup(r => r.GetByIdAsync(1))
               .ReturnsAsync(new Order { Id = 1, Status = OrderStatus.Completed });

        var result = await _service.UpdateStatusAsync(1, OrderStatus.Pending);

        Assert.Equal(ServiceError.Conflict, result.Error);
    }

    [Fact]
    public async Task UpdateStatus_PendingToPreparing_Succeeds()
    {
        var order = new Order { Id = 1, Status = OrderStatus.Pending };
        _orders.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(order);

        var result = await _service.UpdateStatusAsync(1, OrderStatus.Preparing);

        Assert.True(result.Succeeded);
        Assert.Equal(OrderStatus.Preparing, order.Status);
        _orders.Verify(r => r.SaveChangesAsync(), Times.Once);   // it saved exactly once
    }
}
