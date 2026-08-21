using FamilyStation.Core.Models;
using FamilyStation.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace FamilyStation.Api.Data;

public static class SeedData
{
    public static async Task Initialize(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Users.Any())
        {
            context.Users.AddRange(new[]
            {
                new User { Username = "admin", Email = "admin@familystation.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), DisplayName = "管理员", Role = "Admin", IsActive = true },
                new User { Username = "chef", Email = "chef@familystation.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("chef123"), DisplayName = "厨师", Role = "Chef", IsActive = true },
                new User { Username = "user1", Email = "user1@familystation.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123"), DisplayName = "家庭成员1", Role = "Member", IsActive = true }
            });
        }

        if (!context.Ingredients.Any())
        {
            context.Ingredients.AddRange(new[]
            {
                new Ingredient { Name = "番茄", Category = "蔬菜", StockQuantity = 10, Description = "新鲜番茄" },
                new Ingredient { Name = "鸡蛋", Category = "蛋类", StockQuantity = 20, Description = "土鸡蛋" },
                new Ingredient { Name = "猪肉", Category = "肉类", StockQuantity = 5, Description = "五花肉" },
                new Ingredient { Name = "土豆", Category = "蔬菜", StockQuantity = 8, Description = "黄心土豆" },
                new Ingredient { Name = "青椒", Category = "蔬菜", StockQuantity = 6, Description = "尖青椒" },
                new Ingredient { Name = "白菜", Category = "蔬菜", StockQuantity = 12, Description = "大白菜" },
                new Ingredient { Name = "豆腐", Category = "豆制品", StockQuantity = 15, Description = "嫩豆腐" },
                new Ingredient { Name = "虾仁", Category = "海鲜", StockQuantity = 3, Description = "鲜虾仁" }
            });
        }

        if (!context.Recipes.Any())
        {
            context.Recipes.AddRange(new[]
            {
                new Recipe { Name = "番茄炒蛋", Description = "经典家常菜谱，营养丰富", Instructions = "1. 番茄切块，鸡蛋打散\n2. 热油炒蛋至半熟盛出\n3. 炒番茄至软烂\n4. 加入鸡蛋翻炒\n5. 调味出锅", PreparationTime = 15, Difficulty = "Easy", Servings = 2, Category = "快手菜" },
                new Recipe { Name = "红烧肉", Description = "肥而不腻，入口即化", Instructions = "1. 猪肉切块焯水\n2. 炒糖色\n3. 煸炒猪肉\n4. 加入调料炖煮\n5. 大火收汁", PreparationTime = 90, Difficulty = "Medium", Servings = 4, Category = "硬菜" },
                new Recipe { Name = "酸辣土豆丝", Description = "爽脆开胃，简单易做", Instructions = "1. 土豆切丝泡水\n2. 热油爆香辣椒\n3. 快炒土豆丝\n4. 加醋和盐调味\n5. 出锅", PreparationTime = 10, Difficulty = "Easy", Servings = 2, Category = "快手菜" }
            });
        }

        await context.SaveChangesAsync();
    }
}