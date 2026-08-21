namespace FamilyStation.Core.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string DishName { get; set; } = string.Empty;
    public string Request { get; set; } = string.Empty;
    public string MealType { get; set; } = string.Empty;
    public DateTime TargetDate { get; set; }
    public string Status { get; set; } = "Pending";
    public string? RejectReason { get; set; }
    public DateTime OrderedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }

    public User User { get; set; } = null!;
}
