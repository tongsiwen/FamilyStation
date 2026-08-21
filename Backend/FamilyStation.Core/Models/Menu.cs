namespace FamilyStation.Core.Models;

public class Menu
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public bool IsPublished { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MenuRecipe> MenuRecipes { get; set; } = new List<MenuRecipe>();
}

public class MenuRecipe
{
    public int MenuId { get; set; }
    public int RecipeId { get; set; }
    public int Position { get; set; } = 0;

    public Menu Menu { get; set; } = null!;
    public Recipe Recipe { get; set; } = null!;
}
