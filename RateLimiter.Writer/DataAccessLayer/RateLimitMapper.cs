using Riok.Mapperly.Abstractions;
using RateLimiter.Writer.Domain.Entity;

namespace RateLimiter.Writer.DataAccessLayer;

[Mapper]
public partial class RateLimitMapper
{
    public partial RateLimitDb RateLimitToRateLimitDb(RateLimit rateLimit);
    public partial RateLimit RateLimitDbToRateLimit(RateLimitDb rateLimitDb); 
    public partial RateLimit RequestToRateLimit(RateLimitRequest request);
    public partial RateLimitResponse RateLimitToResponse(RateLimit rateLimit);
}