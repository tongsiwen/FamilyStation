using FamilyStation.Core.Interfaces;
using FamilyStation.Core.DTOs;
using FamilyStation.Core.Models;
using FamilyStation.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace FamilyStation.Core.Services;

public class RecipeService : IRecipeService
{
    private readonly ApplicationDbContext _context;

    public RecipeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Recipe>> GetAllRecipesAsync(string? category = null, int page = 1, int pageSize = 20)
    {
        var query = _context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(r => r.Category == category);
        }

        var totalCount = await query.CountAsync();
        var recipes = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return recipes;
    }

    public async Task<Recipe?> GetRecipeByIdAsync(int id)
    {
        return await _context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .Include(r => r.MenuRecipes)
                .ThenInclude(mr => mr.Menu)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<Recipe>> GetRecipesByIngredientsAsync(int[] ingredientIds)
    {
        var recipes = await _context.Recipes
            .Include(r => r.RecipeIngredients)
            .Where(r => r.RecipeIngredients.Any(ri => ingredientIds.Contains(ri.IngredientId)))
            .ToListAsync();

        return recipes;
    }

    public async Task<Recipe> CreateRecipeAsync(CreateRecipeDto dto)
    {
        var recipe = new Recipe
        {
            Name = dto.Name,
            Description = dto.Description,
            Instructions = dto.Instructions,
            PreparationTime = dto.PreparationTime,
            Difficulty = dto.Difficulty,
            Servings = dto.Servings,
            Category = dto.Category,
            ImageUrl = dto.ImageUrl
        };

        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        if (dto.Ingredients != null)
        {
            foreach (var ingredient in dto.Ingredients)
            {
                var recipeIngredient = new RecipeIngredient
                {
                    RecipeId = recipe.Id,
                    IngredientId = ingredient.IngredientId,
                    Quantity = ingredient.Quantity,
                    Unit = ingredient.Unit
                };
                _context.RecipeIngredients.Add(recipeIngredient);
            }
            await _context.SaveChangesAsync();
        }

        return recipe;
    }

    public async Task<Recipe?> UpdateRecipeAsync(int id, UpdateRecipeDto dto)
    {
        var recipe = await _context.Recipes
            .Include(r => r.RecipeIngredients)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
            return null;

        recipe.Name = dto.Name;
        recipe.Description = dto.Description;
        recipe.Instructions = dto.Instructions;
        recipe.PreparationTime = dto.PreparationTime;
        recipe.Difficulty = dto.Difficulty;
        recipe.Servings = dto.Servings;
        recipe.Category = dto.Category;
        recipe.ImageUrl = dto.ImageUrl;
        recipe.UpdatedAt = DateTime.UtcNow;

        // Update ingredients
        _context.RecipeIngredients.RemoveRange(recipe.RecipeIngredients);
        if (dto.Ingredients != null)
        {
            foreach (var ingredient in dto.Ingredients)
            {
                recipe.RecipeIngredients.Add(new RecipeIngredient
                {
                    RecipeId = recipe.Id,
                    IngredientId = ingredient.IngredientId,
                    Quantity = ingredient.Quantity,
                    Unit = ingredient.Unit
                });
            }
        }

        await _context.SaveChangesAsync();
        return recipe;
    }

    public async Task<bool> DeleteRecipeAsync(int id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe == null)
            return false;

        _context.Recipes.Remove(recipe);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Recipe?> ToggleFavoriteAsync(int id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe == null)
            return null;

        recipe.IsFavorite = !recipe.IsFavorite;
        await _context.SaveChangesAsync();
        return recipe;
    }
}
