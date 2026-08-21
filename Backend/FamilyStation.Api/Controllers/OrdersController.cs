using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FamilyStation.Core.DTOs;
using FamilyStation.Core.Interfaces;

namespace FamilyStation.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var orders = await _orderService.GetAllOrdersAsync(page, pageSize);
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var order = await _orderService.CreateOrderAsync(dto);
        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        var order = await _orderService.UpdateOrderStatusAsync(id, dto.Status, dto.RejectReason);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Chef,Admin")]
    public async Task<IActionResult> GetPendingOrders()
    {
        var orders = await _orderService.GetPendingOrdersAsync();
        return Ok(orders);
    }

    [HttpGet("approved")]
    public async Task<IActionResult> GetApprovedOrders(
        [FromQuery] DateTime? date = null,
        [FromQuery] string? mealType = null)
    {
        var orders = await _orderService.GetApprovedOrdersAsync(date, mealType);
        return Ok(orders);
    }

    [HttpPost("by-user")]
    public async Task<IActionResult> GetOrdersByUser()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        var orders = await _orderService.GetOrdersByUserAsync(userId);
        return Ok(orders);
    }
}
