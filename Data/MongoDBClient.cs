using MongoDB.Driver;

namespace task6.Data;

public class MongoDBClient
{
    private readonly IMongoDatabase _database;

    public MongoDBClient(IConfiguration configuration)
    {
        // Читаємо налаштування з appsettings.json
        var connectionString = configuration["MongoDB:ConnectionString"];
        var databaseName = configuration["MongoDB:DatabaseName"];
        
        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<T> GetCollection<T>(string name)
    {
        return _database.GetCollection<T>(name);
    }
}