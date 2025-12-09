using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using task6.Models;
using task6.Services;

namespace task6.Controllers;

[ApiController]
[Route("api/recipes")]
[Authorize] // <--- ОСЬ ЦЕ ЗАХИСТ (Тільки для залогінених)
public class RecipeController : ControllerBase
{
    private readonly RecipeService _service;

    public RecipeController(RecipeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Recipe recipe)
    {
        await _service.CreateAsync(recipe);
        return Ok(recipe);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}