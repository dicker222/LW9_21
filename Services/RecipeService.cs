using task6.Models;
using task6.Repositories;

namespace task6.Services;

public class RecipeService
{
    private readonly RecipeRepository _repository;

    public RecipeService(RecipeRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Recipe>> GetAllAsync() => await _repository.GetAllAsync();
    
    public async Task<Recipe?> GetByIdAsync(string id) => await _repository.GetByIdAsync(id);

    public async Task CreateAsync(Recipe recipe)
    {
        // Валідація з Завдання 4 (рейтинг 0-5)
        if (recipe.Rating < 0) recipe.Rating = 0;
        if (recipe.Rating > 5) recipe.Rating = 5;
        
        await _repository.CreateAsync(recipe);
    }

    public async Task UpdateAsync(Recipe recipe) => await _repository.UpdateAsync(recipe);

    public async Task DeleteAsync(string id) => await _repository.DeleteAsync(id);
}