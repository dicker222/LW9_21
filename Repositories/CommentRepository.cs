using MongoDB.Driver;
using task6.Data;
using task6.Models;

namespace task6.Repositories;

public class CommentRepository
{
    private readonly IMongoCollection<Comment> _collection;

    public CommentRepository(MongoDBClient dbClient)
    {
        _collection = dbClient.GetCollection<Comment>("comments");
    }

    public async Task<List<Comment>> GetAllAsync() => await _collection.Find(_ => true).ToListAsync();
    // Отримати коментарі конкретного рецепту
    public async Task<List<Comment>> GetByRecipeIdAsync(string recipeId) => await _collection.Find(x => x.RecipeId == recipeId).ToListAsync();
    public async Task<Comment?> GetByIdAsync(string id) => await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
    public async Task CreateAsync(Comment item) => await _collection.InsertOneAsync(item);
    public async Task UpdateAsync(Comment item) => await _collection.ReplaceOneAsync(x => x.Id == item.Id, item);
    public async Task DeleteAsync(string id) => await _collection.DeleteOneAsync(x => x.Id == id);
}