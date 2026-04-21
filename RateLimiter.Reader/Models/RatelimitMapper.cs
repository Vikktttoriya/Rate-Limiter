using MongoDB.Driver;
using Riok.Mapperly.Abstractions;

namespace RateLimiter.Reader.Models;

[Mapper]
public partial class RateLimitMapper
{
    public partial RateLimit RateLimitDbToRateLimit(RateLimitDb rateLimitDb); 
    
    public RateLimitChange RateLimitDbToRateLimitChange(ChangeStreamDocument<RateLimitDb> change)
    {
        var fullDoc = change.FullDocument;
        var mapped = fullDoc != null ? RateLimitDbToRateLimit(fullDoc) : null;

        return new RateLimitChange(change.OperationType, change.DocumentKey.GetValue("_id").ToString()!, mapped);
    }
}