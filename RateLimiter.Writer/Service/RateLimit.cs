namespace RateLimiter.Writer.Domain.Entity;

public record RateLimit
{
    public string Route { get; init; }
    public int RequestsPerMinute { get; init; }

    public RateLimit(string route, int requestsPerMinute)
    {
        Route = route;
        RequestsPerMinute = requestsPerMinute;
    }
}