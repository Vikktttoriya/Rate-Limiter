using CSharpFunctionalExtensions;
using RateLimiter.Writer.Domain.Entity;

namespace RateLimiter.Writer.Service;

public interface IRateLimiterWriterService
{
    Task<Result<RateLimit>> CreateAsync(RateLimit rateLimit, CancellationToken cancellationToken);
    Task<Result<RateLimit>> GetByRouteAsync(string route, CancellationToken cancellationToken);
    Task<Result<RateLimit>> UpdateAsync(RateLimit rateLimit, CancellationToken cancellationToken);
    Task<Result<string>> DeleteAsync(string route, CancellationToken cancellationToken);
}