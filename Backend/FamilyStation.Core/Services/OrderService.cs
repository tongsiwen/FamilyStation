using FamilyStation.Core.Interfaces;
using FamilyStation.Core.DTOs;
using FamilyStation.Core.Models;
using FamilyStation.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace FamilyStation.Core.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> GetAllOrdersAsync(int page = 1, int pageSize = 20)
    {
        return await _context.Orders
            .Include(o => o.User)
            .OrderByDescending(o => o.OrderedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<List<Order>> GetOrdersByUserAsync(int userId)
    {
        return await _context.Orders
            .Include(o => o.User)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderedAt)
            .ToListAsync();
    }

    public async Task<List<Order>> GetPendingOrdersAsync()
    {
        return await _context.Orders
            .Include(o => o.User)
            .Where(o => o.Status == "Pending")
            .OrderByDescending(o => o.OrderedAt)
            .ToListAsync();
    }

    public async Task<List<Order>> GetApprovedOrdersAsync(DateTime? date = null, string? mealType = null)
    {
        var query = _context.Orders
            .Include(o => o.User)
            .Where(o => o.Status == "Approved");

        if (date.HasValue)
            query = query.Where(o => o.TargetDate.Date == date.Value.Date);
        if (!string.IsNullOrEmpty(mealType))
            query = query.Where(o => o.MealType == mealType);

        return await query
            .OrderBy(o => o.TargetDate)
            .ThenBy(o => o.MealType)
            .ToListAsync();
    }

    public async Task<Order> CreateOrderAsync(CreateOrderDto dto)
    {
        var order = new Order
        {
            UserId = dto.UserId,
            DishName = dto.DishName,
            Request = dto.Request,
            MealType = dto.MealType,
            TargetDate = dto.TargetDate.Date,
            Status = "Pending",
            OrderedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> UpdateOrderStatusAsync(int id, string status, string? rejectReason = null)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
            return null;

        order.Status = status;
        order.RejectReason = rejectReason;
        order.ProcessedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return order;
    }
}