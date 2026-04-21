namespace RateLimiter.Reader.Service;

public class ReaderHostedService : IHostedService
{
    private readonly IRateLimiterReaderService _rateLimiterService;

    public ReaderHostedService(IRateLimiterReaderService rateLimiterService)
    {
        _rateLimiterService = rateLimiterService;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _rateLimiterService.StartAsyncProcessing(cancellationToken);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return _rateLimiterService.StopAsync(cancellationToken);
    }
}