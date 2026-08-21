using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FamilyStation.Core.Interfaces;
using FamilyStation.Core.DTOs;

namespace FamilyStation.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly IAiService _aiService;

    public AiController(IAiService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("recommend")]
    [Authorize]
    public async Task<IActionResult> Recommend([FromBody] dynamic request)
    {
        // TODO: Implement AI recommendation
        return Ok(new { recipes = new object[0], suggestion = "AI推荐功能开发中" });
    }

    [HttpPost("menu")]
    [Authorize]
    public async Task<IActionResult> GenerateMenu([FromBody] dynamic request)
    {
        // TODO: Implement AI weekly menu generation
        return Ok(new { days = new object[0] });
    }

    [HttpPost("nutrition")]
    [Authorize]
    public async Task<IActionResult> AnalyzeNutrition([FromBody] dynamic request)
    {
        // TODO: Implement AI nutrition analysis
        return Ok(new { analysis = "AI营养分析功能开发中" });
    }

    /// <summary>根据菜名与特殊要求分析所需食材，并与库存做向量比对，返回可能缺少的食材</summary>
    [HttpPost("analyze-dish")]
    [Authorize]
    public async Task<IActionResult> AnalyzeDish([FromBody] AnalyzeDishRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.DishName))
            return BadRequest(new { message = "菜名不能为空" });

        try
        {
            var result = await _aiService.AnalyzeDishIngredientsAsync(request.DishName, request.Request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { message = ex.Message });
        }
    }
}