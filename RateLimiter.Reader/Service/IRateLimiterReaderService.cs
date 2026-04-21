namespace RateLimiter.Reader.Service;

public interface IRateLimiterReaderService
{
    Task StartAsyncProcessing(CancellationToken cancellationToken);
    Task StopAsync(CancellationToken cancellationToken);
    IReadOnlyCollection<Models.RateLimit> GetAllLimits();
    int? GetLimit(string route);
}