using FamilyStation.Core.Interfaces;
using FamilyStation.Core.Models;
using FamilyStation.Core.Data;
using FamilyStation.Core.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace FamilyStation.Core.Services;

public class AiService : IAiService
{
    private readonly ApplicationDbContext _context;
    private readonly IRecipeService _recipeService;
    private readonly IConfiguration _configuration;

    // Agnes 大模型 API 配置（appsettings.json 的 Agnes 节）
    private static readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(60) };

    // 向量比对相似度阈值：低于此值视为库存中没有对应食材
    private const double SimilarityThreshold = 0.5;

    public AiService(ApplicationDbContext context, IRecipeService recipeService, IConfiguration configuration)
    {
        _context = context;
        _recipeService = recipeService;
        _configuration = configuration;
    }

    public async Task<List<Recipe>> GetRecipeRecommendationAsync(
        List<int> ingredientIds,
        Dictionary<string, object>? preferences = null)
    {
        // 当前实现：基于食材匹配推荐菜谱
        // 后期可改为调用大模型 API 生成推荐

        var recipes = await _recipeService.GetRecipesByIngredientsAsync(ingredientIds.ToArray());

        // TODO: 调用大模型 API 进行智能推荐
        // var aiRecommendations = await CallAiApiAsync(ingredientIds, preferences);

        return recipes;
    }

    public async Task<object> GenerateWeeklyMenuAsync(
        List<int> ingredientIds,
        Dictionary<string, object>? preferences = null,
        int days = 7)
    {
        // 当前实现：基于食材生成简易周菜单
        // 后期可改为调用大模型 API

        var recipes = await GetRecipeRecommendationAsync(ingredientIds, preferences);

        var menu = new
        {
            Days = Enumerable.Range(1, days).Select(d => new
            {
                Day = d,
                Date = DateTime.Today.AddDays(d),
                Meals = new[]
                {
                    new { Type = "Breakfast", Recipes = GetRandomRecipes(recipes, 1) },
                    new { Type = "Lunch", Recipes = GetRandomRecipes(recipes, 2) },
                    new { Type = "Dinner", Recipes = GetRandomRecipes(recipes, 2) }
                }
            }).ToList()
        };

        // TODO: 调用大模型 API 生成更智能的周菜单
        // var aiMenu = await CallAiApiForMenuAsync(ingredientIds, preferences, days);

        return menu;
    }

    public async Task<object> AnalyzeNutritionAsync(List<int> recipeIds)
    {
        // 当前实现：返回基础营养信息
        // 后期可调用大模型 API 进行详细分析

        var recipes = new List<Recipe>();
        foreach (var id in recipeIds)
        {
            var recipe = await _context.Recipes
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (recipe != null)
                recipes.Add(recipe);
        }

        // TODO: 调用大模型 API 进行详细营养分析
        // var nutritionAnalysis = await CallAiApiForNutritionAsync(recipes);

        return new
        {
            Recipes = recipes.Select(r => new
            {
                r.Id,
                r.Name,
                EstimatedCalories = EstimateCalories(r),
                PreparationTime = r.PreparationTime,
                Servings = r.Servings
            }).ToList()
        };
    }

    private List<Recipe> GetRandomRecipes(List<Recipe> recipes, int count)
    {
        var random = new Random();
        return recipes.OrderBy(_ => random.Next()).Take(count).ToList();
    }

    private int EstimateCalories(Recipe recipe)
    {
        // 简化的卡路里估算
        return recipe.PreparationTime * 10 * recipe.Servings;
    }

    // ==================== 菜品食材分析（Agnes 大模型 + 向量比对） ====================

    private class AgnesParsedIngredient
    {
        public string Name { get; set; } = "";
        public List<string>? Aliases { get; set; }
    }

    public async Task<DishIngredientAnalysis> AnalyzeDishIngredientsAsync(string dishName, string? request)
    {
        var inventory = await _context.Ingredients.Where(i => i.IsActive).ToListAsync();
        var required = await ParseRequiredIngredientsAsync(dishName, request);

        var results = new List<RequiredIngredientMatch>();
        foreach (var item in required)
        {
            var aliases = (item.Aliases ?? new List<string>())
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Distinct()
                .ToList();

            // 需求侧向量：食材名 + 别名拼接
            var requiredVector = BuildNgramVector(new[] { item.Name }.Concat(aliases).ToArray());

            Ingredient? best = null;
            double bestScore = 0;
            foreach (var inv in inventory)
            {
                // 名称或别名完全一致时直接命中，避免同词异名依赖向量碰运气
                var names = new[] { item.Name }.Concat(aliases);
                if (names.Any(n => string.Equals(n.Trim(), inv.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    best = inv;
                    bestScore = 1.0;
                    break;
                }

                // 库存侧向量：名称 + 描述（如“五花肉”）参与比对
                var invVector = BuildNgramVector(inv.Name, inv.Description);
                var score = CosineSimilarity(requiredVector, invVector);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = inv;
                }
            }

            var matched = best != null && bestScore >= SimilarityThreshold;
            results.Add(new RequiredIngredientMatch(
                item.Name,
                aliases,
                matched,
                Math.Round(bestScore, 2),
                matched ? best!.Id : null,
                matched ? best!.Name : null,
                matched ? best!.StockQuantity : null
            ));
        }

        var missing = results.Where(r => !r.Matched).Select(r => r.Name).ToList();
        var summary = missing.Count == 0
            ? $"做「{dishName}」所需食材库存均已备好"
            : $"做「{dishName}」可能缺少：{string.Join("、", missing)}";

        return new DishIngredientAnalysis(dishName, results, missing, summary);
    }

    /// <summary>调用 Agnes chat completions 解析菜名所需食材（含别名）</summary>
    private async Task<List<AgnesParsedIngredient>> ParseRequiredIngredientsAsync(string dishName, string? request)
    {
        var baseUrl = (_configuration["Agnes:BaseUrl"] ?? "https://apihub.agnes-ai.com/v1").TrimEnd('/');
        var apiKey = _configuration["Agnes:ApiKey"];
        var model = _configuration["Agnes:Model"] ?? "agnes-2.0-flash";
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("未配置 Agnes:ApiKey，无法调用 AI 服务");

        var body = new
        {
            model,
            messages = new object[]
            {
                new
                {
                    role = "system",
                    content = "你是家庭厨房助手。用户给出一道菜名和可选特殊要求，请分析做这道菜需要的主要食材（含特殊要求中额外提到或暗示的食材）。" +
                              "只输出严格 JSON 数组，不要任何其他文字或代码块标记。每个元素格式：{\"name\": \"食材名\", \"aliases\": [\"常见别名1\", \"别名2\"]}，" +
                              "aliases 为该食材的常见别名（如 番茄/西红柿、土豆/马铃薯），没有则空数组。最多 12 个，忽略油盐等基础调料（除非特殊要求提及）。"
                },
                new
                {
                    role = "user",
                    content = $"菜名：{dishName}\n特殊要求：{(string.IsNullOrWhiteSpace(request) ? "无" : request)}"
                }
            }
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/chat/completions")
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
        httpRequest.Headers.Add("Authorization", $"Bearer {apiKey}");

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(httpRequest);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"AI 服务请求失败：{ex.Message}", ex);
        }

        var responseBody = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"AI 服务返回错误（{(int)response.StatusCode}）");

        // 提取模型回复内容，容错处理 markdown 包裹与非纯 JSON 输出
        using var doc = JsonDocument.Parse(responseBody);
        var content = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "";

        var start = content.IndexOf('[');
        var end = content.LastIndexOf(']');
        if (start < 0 || end <= start)
            return new List<AgnesParsedIngredient>();

        var json = content.Substring(start, end - start + 1);
        try
        {
            return JsonSerializer.Deserialize<List<AgnesParsedIngredient>>(json,
                       new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                   ?? new List<AgnesParsedIngredient>();
        }
        catch (JsonException)
        {
            return new List<AgnesParsedIngredient>();
        }
    }

    /// <summary>把若干文本拼成字符 n-gram（单字 + 双字）词频向量</summary>
    private static Dictionary<string, double> BuildNgramVector(params string?[] texts)
    {
        var vector = new Dictionary<string, double>();
        foreach (var raw in texts)
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;
            var text = raw.Trim().ToLowerInvariant();
            foreach (var ch in text)
            {
                if (char.IsWhiteSpace(ch)) continue;
                var gram = ch.ToString();
                vector.TryGetValue(gram, out var count);
                vector[gram] = count + 1;
            }
            for (var i = 0; i < text.Length - 1; i++)
            {
                if (char.IsWhiteSpace(text[i]) || char.IsWhiteSpace(text[i + 1])) continue;
                var gram = text.Substring(i, 2);
                vector.TryGetValue(gram, out var count);
                vector[gram] = count + 1;
            }
        }
        return vector;
    }

    /// <summary>余弦相似度</summary>
    private static double CosineSimilarity(Dictionary<string, double> a, Dictionary<string, double> b)
    {
        if (a.Count == 0 || b.Count == 0) return 0;
        double dot = 0, normA = 0, normB = 0;
        foreach (var kv in a)
        {
            normA += kv.Value * kv.Value;
            if (b.TryGetValue(kv.Key, out var bv)) dot += kv.Value * bv;
        }
        foreach (var kv in b) normB += kv.Value * kv.Value;
        return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }
}
