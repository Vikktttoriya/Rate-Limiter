namespace RateLimiter.Reader.DataAccessLayer;

public class DatabaseOptions
{
    public required string ConnectionString { get; init; }
    public required string DatabaseName { get; init; }
}