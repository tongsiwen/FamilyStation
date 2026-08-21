using FamilyStation.Core.Models;

namespace FamilyStation.Core.DTOs;

// Recipe DTOs
public record CreateRecipeDto(
    string Name,
    string Description,
    string Instructions,
    int PreparationTime,
    string Difficulty,
    int Servings,
    string Category,
    string? ImageUrl = null,
    List<RecipeIngredientDto>? Ingredients = null
);

public record UpdateRecipeDto(
    string Name,
    string Description,
    string Instructions,
    int PreparationTime,
    string Difficulty,
    int Servings,
    string Category,
    string? ImageUrl = null,
    List<RecipeIngredientDto>? Ingredients = null
);

public record RecipeIngredientDto(
    int IngredientId,
    string Quantity,
    string? Unit = null
);

// Ingredient DTOs
public record CreateIngredientDto(
    string Name,
    string Category,
    string? Description = null,
    int StockQuantity = 0,
    DateTime? ExpiryDate = null
);

public record UpdateIngredientDto(
    string Name,
    string Category,
    string? Description = null,
    int StockQuantity = 0,
    DateTime? ExpiryDate = null,
    bool IsActive = true
);

// AI 菜品食材分析 DTOs
public record AnalyzeDishRequest(
    string DishName,
    string? Request = null
);

public record RequiredIngredientMatch(
    string Name,
    List<string> Aliases,
    bool Matched,
    double Similarity,
    int? IngredientId,
    string? IngredientName,
    int? StockQuantity
);

public record DishIngredientAnalysis(
    string DishName,
    List<RequiredIngredientMatch> RequiredIngredients,
    List<string> MissingIngredients,
    string Summary
);

// Order DTOs
public record CreateOrderDto(
    int UserId,
    string DishName,
    string Request,
    string MealType,
    DateTime TargetDate
);

public record UpdateOrderStatusDto(
    string Status,
    string? RejectReason = null
);

// Menu DTOs
public record CreateMenuDto(
    DateTime Date,
    string Type,
    string? Notes = null,
    List<int> RecipeIds = null!
);

// Auth DTOs
public record LoginRequest(
    string Username,
    string Password
);

public record RegisterRequest(
    string Username,
    string Email,
    string Password,
    string? DisplayName = null
);

public record AuthResponse(
    UserDto User,
    string Token,
    DateTime ExpiresAt
);

public record UserDto(
    int Id,
    string Username,
    string Email,
    string? DisplayName,
    string Role,
    DateTime CreatedAt,
    bool IsActive
);