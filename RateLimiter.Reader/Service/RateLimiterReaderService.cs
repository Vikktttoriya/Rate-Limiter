using System.Collections.Concurrent;
using System.Threading.Channels;
using MongoDB.Driver;
using RateLimiter.Reader.Models;
using RateLimiter.Reader.Repository;

namespace RateLimiter.Reader.Service;

public class RateLimiterReaderService : IRateLimiterReaderService
{
    private readonly IReaderRepository _repository;
    private readonly ConcurrentDictionary<string, Models.RateLimit> _limits = new();
    private readonly ConcurrentDictionary<string, string> _idByRoute = new();
    private readonly ILogger<RateLimiterReaderService> _logger;
    private readonly Channel<RateLimitChange> _channel;

    private CancellationTokenSource? _cancellationTokenSource;
    private Task? _subscriptionTask;
    private Task? _processingTask;

    public RateLimiterReaderService(IReaderRepository repository, ILogger<RateLimiterReaderService> logger)
    {
        _repository = repository;
        _logger = logger;
        _channel = Channel.CreateUnbounded<RateLimitChange>();
    }

    public async Task StartAsyncProcessing(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Start loading data");
        await foreach (var rateLimit in _repository.GetAllRateLimitsAsync(cancellationToken))
        {
                _limits[rateLimit.Route] = rateLimit;
                _idByRoute[rateLimit.Route] = rateLimit.Id;
                _logger.LogInformation("Rate limit: {Id} {Route} {RequestsPerMinute}", rateLimit.Id, rateLimit.Route, rateLimit.RequestsPerMinute);
        }

        _cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _subscriptionTask = Task.Run(() => SubscribeToChanges(_cancellationTokenSource.Token), _cancellationTokenSource.Token);
        _processingTask = Task.Run(() => ProcessChangesAsync(_cancellationTokenSource.Token), _cancellationTokenSource.Token);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stop subscription");
        _cancellationTokenSource?.Cancel();
        if (_subscriptionTask != null)
            await _subscriptionTask;
        if (_processingTask != null)
            await _processingTask;
    }
    
    private async Task SubscribeToChanges(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Start subscription");
            await foreach (var change in _repository.WatchRateLimitChangesAsync(cancellationToken))
            {
                _logger.LogDebug("Received change in buffer: {OperationType}", change.OperationType);
                await _channel.Writer.WriteAsync(change, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Subscription cancelled.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during subscription.");
        }
        finally
        {
            _channel.Writer.Complete();
        }
    }
    
    private async Task ProcessChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await foreach (var change in _channel.Reader.ReadAllAsync(cancellationToken))
            {
                _logger.LogInformation("{OpType}", change.OperationType);
                switch (change.OperationType)
                {
                    case ChangeStreamOperationType.Insert:
                    case ChangeStreamOperationType.Replace:
                    case ChangeStreamOperationType.Update:
                        if (change.RateLimit is not null)
                        {
                            _limits[change.RateLimit.Route] = change.RateLimit;
                            _idByRoute[change.RateLimit.Route] = change.Id;
                            _logger.LogInformation("Rate limit: {Id} {Route} {Rpm}", change.RateLimit.Id,
                                change.RateLimit.Route, change.RateLimit.RequestsPerMinute);
                        }
                        break;

                    case ChangeStreamOperationType.Delete:
                        var route = _idByRoute.FirstOrDefault(kvp => kvp.Value == change.Id).Key;
                        if (!string.IsNullOrEmpty(route))
                        {
                            _limits.TryRemove(route, out _);
                            _idByRoute.TryRemove(route, out _);
                            _logger.LogInformation("Rate limit: {Route}", route);
                        }
                        break;
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Processing cancelled.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during processing.");
        }
    }

    public IReadOnlyCollection<Models.RateLimit> GetAllLimits()
    {
        return _limits.Values.ToList();
    }
    
    public int? GetLimit(string route) =>
        _limits.GetValueOrDefault(route)?.RequestsPerMinute;
}