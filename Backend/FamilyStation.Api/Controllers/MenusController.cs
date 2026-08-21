using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FamilyStation.Core.DTOs;
using FamilyStation.Core.Interfaces;

namespace FamilyStation.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenusController : ControllerBase
{
    private readonly IMenuService _menuService;

    public MenusController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMenus([FromQuery] DateTime? date = null, [FromQuery] string? type = null)
    {
        return Ok(await _menuService.GetMenusAsync(date, type));
    }

    [HttpGet("today")]
    public async Task<IActionResult> GetTodayMenu([FromQuery] string type = "Dinner")
    {
        return Ok(await _menuService.GetTodayMenuAsync(type));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMenu(int id)
    {
        var menu = await _menuService.GetMenuByIdAsync(id);
        return menu == null ? NotFound() : Ok(menu);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateMenu([FromBody] CreateMenuDto dto)
    {
        var menu = await _menuService.CreateMenuAsync(dto);
        return CreatedAtAction(nameof(GetMenu), new { id = menu.Id }, menu);
    }

    [HttpPut("{id}/publish")]
    [Authorize]
    public async Task<IActionResult> PublishMenu(int id)
    {
        var menu = await _menuService.PublishMenuAsync(id);
        return menu == null ? NotFound() : Ok(menu);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteMenu(int id)
    {
        return await _menuService.DeleteMenuAsync(id) ? NoContent() : NotFound();
    }
}