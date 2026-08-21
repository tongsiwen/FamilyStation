using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FamilyStation.Core.DTOs;
using FamilyStation.Core.Interfaces;

namespace FamilyStation.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngredientsController : ControllerBase
{
    private readonly IIngredientService _ingredientService;
    public IngredientsController(IIngredientService ingredientService) { _ingredientService = ingredientService; }

    [HttpGet]
    public async Task<IActionResult> GetIngredients([FromQuery] string? category = null)
    {
        return Ok(await _ingredientService.GetAllIngredientsAsync(category));
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        return Ok(await _ingredientService.GetLowStockIngredientsAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetIngredient(int id)
    {
        var i = await _ingredientService.GetIngredientByIdAsync(id);
        return i == null ? NotFound() : Ok(i);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateIngredient([FromBody] CreateIngredientDto dto)
    {
        return CreatedAtAction(nameof(GetIngredient), new { id = (await _ingredientService.CreateIngredientAsync(dto)).Id }, await _ingredientService.CreateIngredientAsync(dto));
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateIngredient(int id, [FromBody] UpdateIngredientDto dto)
    {
        var i = await _ingredientService.UpdateIngredientAsync(id, dto);
        return i == null ? NotFound() : Ok(i);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteIngredient(int id)
    {
        return await _ingredientService.DeleteIngredientAsync(id) ? NoContent() : NotFound();
    }
}