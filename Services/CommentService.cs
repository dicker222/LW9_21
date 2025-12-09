using task6.Models;
using task6.Repositories;

namespace task6.Services;

public class CommentService
{
    private readonly CommentRepository _repo;

    public CommentService(CommentRepository repo) => _repo = repo;

    public async Task<List<Comment>> GetAllAsync() => await _repo.GetAllAsync();
    public async Task<List<Comment>> GetByRecipeIdAsync(string recipeId) => await _repo.GetByRecipeIdAsync(recipeId);
    public async Task CreateAsync(Comment item)
    {
        item.CreatedAt = DateTime.UtcNow; // Ставимо час автоматично
        await _repo.CreateAsync(item);
    }
    public async Task UpdateAsync(Comment item) => await _repo.UpdateAsync(item);
    public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);
}