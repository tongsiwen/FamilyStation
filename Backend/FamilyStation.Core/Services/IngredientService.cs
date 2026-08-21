using FamilyStation.Core.Interfaces;
using FamilyStation.Core.DTOs;
using FamilyStation.Core.Models;
using FamilyStation.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace FamilyStation.Core.Services;

public class IngredientService : IIngredientService
{
    private readonly ApplicationDbContext _context;

    public IngredientService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Ingredient>> GetAllIngredientsAsync(string? category = null)
    {
        var query = _context.Ingredients.AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(i => i.Category == category);
        }

        return await query
            .OrderBy(i => i.Category)
            .ThenBy(i => i.Name)
            .ToListAsync();
    }

    public async Task<List<Ingredient>> GetLowStockIngredientsAsync(int threshold = 5)
    {
        return await _context.Ingredients
            .Where(i => i.StockQuantity <= threshold && i.IsActive)
            .OrderBy(i => i.StockQuantity)
            .ToListAsync();
    }

    public async Task<Ingredient?> GetIngredientByIdAsync(int id)
    {
        return await _context.Ingredients.FindAsync(id);
    }

    public async Task<Ingredient> CreateIngredientAsync(CreateIngredientDto dto)
    {
        var ingredient = new Ingredient
        {
            Name = dto.Name,
            Category = dto.Category,
            Description = dto.Description,
            StockQuantity = dto.StockQuantity,
            ExpiryDate = dto.ExpiryDate
        };

        _context.Ingredients.Add(ingredient);
        await _context.SaveChangesAsync();

        return ingredient;
    }

    public async Task<Ingredient?> UpdateIngredientAsync(int id, UpdateIngredientDto dto)
    {
        var ingredient = await _context.Ingredients.FindAsync(id);
        if (ingredient == null)
            return null;

        ingredient.Name = dto.Name;
        ingredient.Category = dto.Category;
        ingredient.Description = dto.Description;
        ingredient.StockQuantity = dto.StockQuantity;
        ingredient.ExpiryDate = dto.ExpiryDate;
        ingredient.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
        return ingredient;
    }

    public async Task<bool> DeleteIngredientAsync(int id)
    {
        var ingredient = await _context.Ingredients.FindAsync(id);
        if (ingredient == null)
            return false;

        _context.Ingredients.Remove(ingredient);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateStockAsync(int id, int quantity)
    {
        var ingredient = await _context.Ingredients.FindAsync(id);
        if (ingredient == null)
            return false;

        ingredient.StockQuantity = quantity;
        await _context.SaveChangesAsync();
        return true;
    }
}
