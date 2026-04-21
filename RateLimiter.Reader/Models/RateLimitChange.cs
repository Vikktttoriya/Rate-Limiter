using MongoDB.Driver;

namespace RateLimiter.Reader.Models;

public record RateLimitChange(ChangeStreamOperationType OperationType, string Id, Models.RateLimit? RateLimit);