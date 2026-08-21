using FamilyStation.Core.Interfaces;
using FamilyStation.Core.DTOs;
using FamilyStation.Core.Models;
using FamilyStation.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace FamilyStation.Core.Services;

public class MenuService : IMenuService
{
    private readonly ApplicationDbContext _context;

    public MenuService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Menu>> GetMenusAsync(DateTime? date = null, string? type = null)
    {
        var query = _context.Menus
            .Include(m => m.MenuRecipes)
                .ThenInclude(mr => mr.Recipe)
            .AsQueryable();

        if (date.HasValue)
        {
            query = query.Where(m => m.Date.Date == date.Value.Date);
        }

        if (!string.IsNullOrEmpty(type))
        {
            query = query.Where(m => m.Type == type);
        }

        return await query
            .OrderByDescending(m => m.Date)
            .ToListAsync();
    }

    public async Task<Menu?> GetMenuByIdAsync(int id)
    {
        return await _context.Menus
            .Include(m => m.MenuRecipes)
                .ThenInclude(mr => mr.Recipe)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Menu?> GetTodayMenuAsync(string type = "Dinner")
    {
        return await _context.Menus
            .Include(m => m.MenuRecipes)
                .ThenInclude(mr => mr.Recipe)
            .Where(m => m.Date.Date == DateTime.Today && m.Type == type)
            .OrderByDescending(m => m.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<Menu> CreateMenuAsync(CreateMenuDto dto)
    {
        var menu = new Menu
        {
            Date = dto.Date,
            Type = dto.Type,
            Notes = dto.Notes,
            IsPublished = false
        };

        _context.Menus.Add(menu);
        await _context.SaveChangesAsync();

        if (dto.RecipeIds != null)
        {
            int position = 0;
            foreach (var recipeId in dto.RecipeIds)
            {
                var menuRecipe = new MenuRecipe
                {
                    MenuId = menu.Id,
                    RecipeId = recipeId,
                    Position = position++
                };
                _context.MenuRecipes.Add(menuRecipe);
            }
            await _context.SaveChangesAsync();
        }

        return menu;
    }

    public async Task<Menu?> PublishMenuAsync(int id)
    {
        var menu = await _context.Menus.FindAsync(id);
        if (menu == null)
            return null;

        menu.IsPublished = true;
        await _context.SaveChangesAsync();

        return menu;
    }

    public async Task<bool> DeleteMenuAsync(int id)
    {
        var menu = await _context.Menus
            .Include(m => m.MenuRecipes)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menu == null)
            return false;

        _context.MenuRecipes.RemoveRange(menu.MenuRecipes);
        _context.Menus.Remove(menu);
        await _context.SaveChangesAsync();

        return true;
    }
}
