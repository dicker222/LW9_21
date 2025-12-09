using MongoDB.Driver;
using task6.Data;
using task6.Models;

namespace task6.Repositories;

public class RecipeRepository
{
    private readonly IMongoCollection<Recipe> _recipes;

    public RecipeRepository(MongoDBClient dbClient)
    {
        _recipes = dbClient.GetCollection<Recipe>("recipes");
    }

    public async Task<List<Recipe>> GetAllAsync() => 
        await _recipes.Find(_ => true).ToListAsync();

    public async Task<Recipe?> GetByIdAsync(string id) => 
        await _recipes.Find(r => r.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Recipe recipe) => 
        await _recipes.InsertOneAsync(recipe);

    public async Task UpdateAsync(Recipe recipe) => 
        await _recipes.ReplaceOneAsync(r => r.Id == recipe.Id, recipe);

    public async Task DeleteAsync(string id) => 
        await _recipes.DeleteOneAsync(r => r.Id == id);
}