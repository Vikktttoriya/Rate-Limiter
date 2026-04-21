using CSharpFunctionalExtensions;
using FluentValidation;
using RateLimiter.Writer.Domain.Entity;
using RateLimiter.Writer.Repository;

namespace RateLimiter.Writer.Service;

public class RateLimiterWriterService : IRateLimiterWriterService
{
    private readonly IWriterRepository _writerRepository;
    private readonly IValidator<RateLimit> _validator;

    public RateLimiterWriterService(IWriterRepository writerRepository, IValidator<RateLimit> validator)
    {
        _writerRepository = writerRepository;
        _validator = validator;
    }
    
    public async Task<Result<RateLimit>> CreateAsync(RateLimit rateLimit, CancellationToken cancellationToken)
    {
        var result = _validator.Validate(rateLimit);
        return !result.IsValid ? Result.Failure<RateLimit>($"Wrong input parameters") : await _writerRepository.CreateAsync(rateLimit, cancellationToken);
    }

    public Task<Result<RateLimit>> GetByRouteAsync(string route, CancellationToken cancellationToken)
    {
        return _writerRepository.GetByRouteAsync(route, cancellationToken);
    }

    public async Task<Result<RateLimit>> UpdateAsync(RateLimit rateLimit, CancellationToken cancellationToken)
    {
        var result = _validator.Validate(rateLimit);
        return !result.IsValid ? Result.Failure<RateLimit>($"Wrong input parameters") : await _writerRepository.UpdateAsync(rateLimit, cancellationToken);
    }

    public Task<Result<String>> DeleteAsync(string route, CancellationToken cancellationToken)
    {
        return _writerRepository.DeleteAsync(route, cancellationToken);
    }
}