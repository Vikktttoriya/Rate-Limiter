namespace RateLimiter.Reader.Models;

public record RateLimit
{
    public string Id { get; init; }
    public string Route { get; init; }
    public int RequestsPerMinute { get; init; }

    public RateLimit(string id, string route, int requestsPerMinute)
    {
        Id = id;
        Route = route;
        RequestsPerMinute = requestsPerMinute;
    }
}