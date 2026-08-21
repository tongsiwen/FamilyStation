using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FamilyStation.Core.DTOs;
using FamilyStation.Core.Interfaces;

namespace FamilyStation.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly IRecipeService _recipeService;
    public RecipesController(IRecipeService recipeService) { _recipeService = recipeService; }

    [HttpGet]
    public async Task<IActionResult> GetRecipes([FromQuery] string? category = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Ok(await _recipeService.GetAllRecipesAsync(category, page, pageSize));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRecipe(int id)
    {
        var r = await _recipeService.GetRecipeByIdAsync(id);
        return r == null ? NotFound() : Ok(r);
    }

    [HttpGet("by-ingredients")]
    public async Task<IActionResult> GetByIngredients([FromQuery] int[] ingredientIds)
    {
        return Ok(await _recipeService.GetRecipesByIngredientsAsync(ingredientIds));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateRecipe([FromBody] CreateRecipeDto dto)
    {
        var recipe = await _recipeService.CreateRecipeAsync(dto);
        return CreatedAtAction(nameof(GetRecipe), new { id = recipe.Id }, recipe);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateRecipe(int id, [FromBody] UpdateRecipeDto dto)
    {
        var r = await _recipeService.UpdateRecipeAsync(id, dto);
        return r == null ? NotFound() : Ok(r);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteRecipe(int id)
    {
        return await _recipeService.DeleteRecipeAsync(id) ? NoContent() : NotFound();
    }

    [HttpPost("upload-image")]
    [Authorize]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "请选择要上传的图片" });

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            return BadRequest(new { message = "仅支持 jpg、jpeg、png、gif、webp 格式的图片" });

        var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "recipes");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsDir, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Ok(new { url = $"/uploads/recipes/{fileName}" });
    }

    [HttpPost("{id}/favorite")]
    public async Task<IActionResult> ToggleFavorite(int id)
    {
        var r = await _recipeService.ToggleFavoriteAsync(id);
        return r == null ? NotFound() : Ok(r);
    }
}