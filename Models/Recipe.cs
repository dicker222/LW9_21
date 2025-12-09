using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace task6.Models;

public class Recipe
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("title")]
    public string Title { get; set; } = string.Empty;

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("ingredients")]
    public string Ingredients { get; set; } = string.Empty;

    [BsonElement("rating")]
    public double Rating { get; set; }
}