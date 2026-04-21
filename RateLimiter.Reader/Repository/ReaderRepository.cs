using System.Runtime.CompilerServices;
using MongoDB.Driver;
using RateLimiter.Reader.DataAccessLayer;
using RateLimiter.Reader.Models;
using RateLimitMapper = RateLimiter.Reader.Models.RateLimitMapper;

namespace RateLimiter.Reader.Repository;

public class ReaderRepository : IReaderRepository
{
    private readonly MongoDbContext _context;
    private readonly RateLimitMapper _mapper;

    public ReaderRepository(MongoDbContext context, RateLimitMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async IAsyncEnumerable<RateLimit> GetAllRateLimitsAsync([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var cursor = await _context.RateLimits.FindAsync(
            FilterDefinition<RateLimitDb>.Empty,
            cancellationToken: cancellationToken);

        await foreach (var doc in cursor.ToAsyncEnumerable().WithCancellation(cancellationToken))
        {
            yield return _mapper.RateLimitDbToRateLimit(doc);
        }
    }

    public async IAsyncEnumerable<RateLimitChange> WatchRateLimitChangesAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var cursor = await _context.RateLimits.WatchAsync(
            new ChangeStreamOptions
            {
                FullDocument = ChangeStreamFullDocumentOption.UpdateLookup
            },
            cancellationToken: cancellationToken);

        await foreach (var change in cursor.ToAsyncEnumerable().WithCancellation(cancellationToken))
        {
            yield return _mapper.RateLimitDbToRateLimitChange(change);
        }
    }
}