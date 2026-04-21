using RateLimiter.Reader.Models;

namespace RateLimiter.Reader.Repository;

public interface IReaderRepository
{
    IAsyncEnumerable<RateLimit> GetAllRateLimitsAsync(CancellationToken cancellationToken);
    IAsyncEnumerable<RateLimitChange> WatchRateLimitChangesAsync(CancellationToken cancellationToken);
}