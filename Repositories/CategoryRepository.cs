using MongoDB.Driver;
using task6.Data;
using task6.Models;

namespace task6.Repositories;

public class CategoryRepository
{
    private readonly IMongoCollection<Category> _collection;

    public CategoryRepository(MongoDBClient dbClient)
    {
        _collection = dbClient.GetCollection<Category>("categories");
    }

    public async Task<List<Category>> GetAllAsync() => await _collection.Find(_ => true).ToListAsync();
    public async Task<Category?> GetByIdAsync(string id) => await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
    public async Task CreateAsync(Category item) => await _collection.InsertOneAsync(item);
    public async Task UpdateAsync(Category item) => await _collection.ReplaceOneAsync(x => x.Id == item.Id, item);
    public async Task DeleteAsync(string id) => await _collection.DeleteOneAsync(x => x.Id == id);
}