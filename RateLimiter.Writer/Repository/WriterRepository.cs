using CSharpFunctionalExtensions;
using MongoDB.Driver;
using RateLimiter.Writer.DataAccessLayer;
using RateLimiter.Writer.Domain.Entity;

namespace RateLimiter.Writer.Repository;

public class WriterRepository : IWriterRepository
{
    private readonly MongoDbContext _context;
    private readonly RateLimitMapper _mapper;

    public WriterRepository(MongoDbContext context, RateLimitMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<Result<RateLimit>> CreateAsync(RateLimit rateLimit, CancellationToken cancellationToken)
    {
        var exists = await GetByRouteAsync(rateLimit.Route, cancellationToken);
        if (exists.IsSuccess)
            return Result.Failure<RateLimit>($"Rate limit for route {rateLimit.Route} already exists");
        
        var rateLimitDb = _mapper.RateLimitToRateLimitDb(rateLimit);
        await _context.RateLimits.InsertOneAsync(rateLimitDb, cancellationToken: cancellationToken);

        return Result.Success(rateLimit);
    }

    public async Task<Result<RateLimit>> GetByRouteAsync(string route, CancellationToken cancellationToken)
    {
        var rateLimitDb = await _context.RateLimits
            .Find(x => x.Route == route)
            .FirstOrDefaultAsync(cancellationToken);

        if (rateLimitDb is null)
            return Result.Failure<RateLimit>($"Rate limit for route {route} doesn't exist.");

        var rateLimit = _mapper.RateLimitDbToRateLimit(rateLimitDb);
        return Result.Success(rateLimit);
    }

    public async Task<Result<RateLimit>> UpdateAsync(RateLimit rateLimit, CancellationToken cancellationToken)
    {
        var rateLimitDb = _mapper.RateLimitToRateLimitDb(rateLimit);
        var update = Builders<RateLimitDb>.Update
            .Set(x => x.RequestsPerMinute, rateLimitDb.RequestsPerMinute);

        var result = await _context.RateLimits
            .UpdateOneAsync(
                x => x.Route == rateLimitDb.Route,
                update,
                cancellationToken: cancellationToken
            );

        if (result.MatchedCount == 0)
            return Result.Failure<RateLimit>($"Rate limit for route {rateLimit.Route} doesn't exist.");

        return Result.Success(rateLimit);
    }

    public async Task<Result<String>> DeleteAsync(string route, CancellationToken cancellationToken)
    {
        var result = await _context.RateLimits
            .DeleteOneAsync(x => x.Route == route, cancellationToken);

        return result.DeletedCount > 0
            ? Result.Success(route)
            : Result.Failure<string>($"Rate limit for route {route} doesn't exist.");
    }
}