using Grpc.Core;
using RateLimiter.Reader.Service;

namespace RateLimiter.Reader.Controllers;

public class ReaderGrpcController : Reader.ReaderBase
{
    private readonly IRateLimiterReaderService _rateLimiterReaderService;

    public ReaderGrpcController(IRateLimiterReaderService rateLimiterReaderService)
    {
        _rateLimiterReaderService = rateLimiterReaderService;
    }

    public override Task<GetAllLimitsResponse> GetAllLimits(GetAllLimitsRequest request, ServerCallContext context)
    {
        var limits = _rateLimiterReaderService
            .GetAllLimits()
            .Select(l => new GrpcRateLimit(){
                Id = l.Id,
                Route = l.Route,
                RequestsPerMinute = l.RequestsPerMinute
            });

        var response = new GetAllLimitsResponse();
        response.RateLimits.AddRange(limits);

        return Task.FromResult(response);
    }
}