using FluentValidation;
using RateLimiter.Writer.Domain.Entity;

namespace RateLimiter.Writer.DataAccessLayer;

public class RateLimitValidator : AbstractValidator<RateLimit>
{
    public RateLimitValidator()
    {
        RuleFor(r => r.Route).NotEmpty();
        RuleFor(r => r.RequestsPerMinute).GreaterThan(0).NotEmpty();
    }
}