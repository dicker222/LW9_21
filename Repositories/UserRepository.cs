using MongoDB.Driver;
using task6.Data;
using task6.Models;

namespace task6.Repositories;

public class UserRepository
{
    private readonly IMongoCollection<User> _users;

    public UserRepository(MongoDBClient dbClient)
    {
        _users = dbClient.GetCollection<User>("users");
    }

    public async Task CreateAsync(User user) => 
        await _users.InsertOneAsync(user);

    public async Task<User?> GetByEmailAsync(string email) => 
        await _users.Find(u => u.Email == email).FirstOrDefaultAsync();

    public async Task<User?> GetByIdAsync(string id) => 
        await _users.Find(u => u.Id == id).FirstOrDefaultAsync();

    public async Task UpdateAsync(User user) => 
        await _users.ReplaceOneAsync(u => u.Id == user.Id, user);
}