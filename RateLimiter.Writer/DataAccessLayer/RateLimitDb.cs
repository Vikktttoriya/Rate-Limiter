using MongoDB.Bson.Serialization.Attributes;

namespace RateLimiter.Writer.DataAccessLayer;

[BsonIgnoreExtraElements]
public record RateLimitDb(
    [property: BsonElement("route"), BsonRequired] string Route,
    [property: BsonElement("requests_per_minute"), BsonRequired] int RequestsPerMinute
);