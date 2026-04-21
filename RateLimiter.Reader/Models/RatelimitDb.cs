using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RateLimiter.Reader.Models;

public record RateLimitDb(
    [property: BsonId, BsonRepresentation(BsonType.ObjectId)] string Id,
    [property: BsonElement("route"), BsonRequired] string Route,
    [property: BsonElement("requests_per_minute"), BsonRequired] int RequestsPerMinute
);