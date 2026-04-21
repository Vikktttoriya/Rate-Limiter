using RateLimiter.Writer.Domain.Entity;
using CSharpFunctionalExtensions;

namespace RateLimiter.Writer.Repository;

public interface IWriterRepository
{
    Task<Result<RateLimit>> CreateAsync(RateLimit rateLimit, CancellationToken cancellationToken);
    Task<Result<RateLimit>> GetByRouteAsync(string route, CancellationToken cancellationToken);
    Task<Result<RateLimit>> UpdateAsync(RateLimit rateLimit, CancellationToken cancellationToken);
    Task<Result<String>> DeleteAsync(string route, CancellationToken cancellationToken);
}