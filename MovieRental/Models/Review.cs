using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
public class Review
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)] public string? Id { get; set; }
    public string MovieId { get; set; } = "";
    public string Author { get; set; } = "";
    public string Comment { get; set; } = "";
    public int Rating { get; set; }
}