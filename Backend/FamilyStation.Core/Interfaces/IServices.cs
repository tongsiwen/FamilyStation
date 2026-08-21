using FamilyStation.Core.Models;
using FamilyStation.Core.DTOs;

namespace FamilyStation.Core.Interfaces;

public interface IRecipeService
{
    Task<List<Recipe>> GetAllRecipesAsync(string? category = null, int page = 1, int pageSize = 20);
    Task<Recipe?> GetRecipeByIdAsync(int id);
    Task<List<Recipe>> GetRecipesByIngredientsAsync(int[] ingredientIds);
    Task<Recipe> CreateRecipeAsync(CreateRecipeDto dto);
    Task<Recipe?> UpdateRecipeAsync(int id, UpdateRecipeDto dto);
    Task<bool> DeleteRecipeAsync(int id);
    Task<Recipe?> ToggleFavoriteAsync(int id);
}

public interface IIngredientService
{
    Task<List<Ingredient>> GetAllIngredientsAsync(string? category = null);
    Task<List<Ingredient>> GetLowStockIngredientsAsync(int threshold = 5);
    Task<Ingredient?> GetIngredientByIdAsync(int id);
    Task<Ingredient> CreateIngredientAsync(CreateIngredientDto dto);
    Task<Ingredient?> UpdateIngredientAsync(int id, UpdateIngredientDto dto);
    Task<bool> DeleteIngredientAsync(int id);
    Task<bool> UpdateStockAsync(int id, int quantity);
}

public interface IOrderService
{
    Task<List<Order>> GetAllOrdersAsync(int page = 1, int pageSize = 20);
    Task<Order?> GetOrderByIdAsync(int id);
    Task<List<Order>> GetOrdersByUserAsync(int userId);
    Task<List<Order>> GetPendingOrdersAsync();
    Task<List<Order>> GetApprovedOrdersAsync(DateTime? date = null, string? mealType = null);
    Task<Order> CreateOrderAsync(CreateOrderDto dto);
    Task<Order?> UpdateOrderStatusAsync(int id, string status, string? rejectReason = null);
}

public interface IMenuService
{
    Task<List<Menu>> GetMenusAsync(DateTime? date = null, string? type = null);
    Task<Menu?> GetMenuByIdAsync(int id);
    Task<Menu?> GetTodayMenuAsync(string type = "Dinner");
    Task<Menu> CreateMenuAsync(CreateMenuDto dto);
    Task<Menu?> PublishMenuAsync(int id);
    Task<bool> DeleteMenuAsync(int id);
}

public interface IAiService
{
    Task<List<Recipe>> GetRecipeRecommendationAsync(List<int> ingredientIds, Dictionary<string, object>? preferences = null);
    Task<object> GenerateWeeklyMenuAsync(List<int> ingredientIds, Dictionary<string, object>? preferences = null, int days = 7);
    Task<object> AnalyzeNutritionAsync(List<int> recipeIds);
    /// <summary>
    /// 根据菜名与特殊要求解析所需食材，并与当前库存做向量相似度比对，返回可能缺少的食材
    /// </summary>
    Task<DishIngredientAnalysis> AnalyzeDishIngredientsAsync(string dishName, string? request);
}

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<User?> GetUserByIdAsync(int id);
    Task<List<User>> GetAllUsersAsync();
    Task<User?> UpdateUserRoleAsync(int id, string newRole);
    Task<bool> DeleteUserAsync(int id);
    Task<User?> ToggleUserActiveAsync(int id);
}