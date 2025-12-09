using task6.Models;
using task6.Repositories;

namespace task6.Services;

public class CategoryService
{
    private readonly CategoryRepository _repo;

    public CategoryService(CategoryRepository repo) => _repo = repo;

    public async Task<List<Category>> GetAllAsync() => await _repo.GetAllAsync();
    public async Task<Category?> GetByIdAsync(string id) => await _repo.GetByIdAsync(id);
    public async Task CreateAsync(Category item) => await _repo.CreateAsync(item);
    public async Task UpdateAsync(Category item) => await _repo.UpdateAsync(item);
    public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);
}