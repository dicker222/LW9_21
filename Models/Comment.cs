using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace task6.Models;

public class Comment
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("text")]
    public string Text { get; set; } = string.Empty;

    [BsonElement("recipeId")]
    public string RecipeId { get; set; } = string.Empty; // ID рецепта, до якого коментар

    [BsonElement("userId")]
    public string UserId { get; set; } = string.Empty; // Хто написав

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}