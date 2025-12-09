using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using task6.Models;
using task6.Services;
using System.Security.Claims;

namespace task6.Controllers;

[ApiController]
[Route("api/comments")]
[Authorize]
public class CommentController : ControllerBase
{
    private readonly CommentService _service;

    public CommentController(CommentService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("recipe/{recipeId}")]
    public async Task<IActionResult> GetByRecipe(string recipeId)
    {
        return Ok(await _service.GetByRecipeIdAsync(recipeId));
    }

    [HttpPost]
    public async Task<IActionResult> Create(Comment comment)
    {
        // Автоматично беремо ID юзера з токена (щоб знати хто написав)
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                     ?? User.FindFirst("sub")?.Value;
        
        if (userId != null) comment.UserId = userId;

        await _service.CreateAsync(comment);
        return Ok(comment);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}