using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using task6.Models;
using task6.Services;

namespace task6.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize] // Доступ тільки з токеном
public class CategoryController : ControllerBase
{
    private readonly CategoryService _service;

    public CategoryController(CategoryService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Category category)
    {
        await _service.CreateAsync(category);
        return Ok(category);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Category category)
    {
        category.Id = id;
        await _service.UpdateAsync(category);
        return Ok(category);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}