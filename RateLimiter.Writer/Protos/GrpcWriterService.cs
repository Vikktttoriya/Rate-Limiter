using Grpc.Core;
using RateLimiter.Writer.DataAccessLayer;
using RateLimiter.Writer.Service;

namespace RateLimiter.Writer.Protos;

public class GrpcWriterService : WriterService.WriterServiceBase
{
    private readonly IRateLimiterWriterService _writerService;
    private readonly RateLimitMapper _rateLimitMapper;

    public GrpcWriterService(IRateLimiterWriterService writerService, RateLimitMapper rateLimitMapper)
    {
        _writerService = writerService;
        _rateLimitMapper = rateLimitMapper;
    }
    
    public override async Task<RateLimitResponse> CreateLimit(RateLimitRequest request, ServerCallContext context)
    {
        var rateLimit = _rateLimitMapper.RequestToRateLimit(request);
        var result = await _writerService.CreateAsync(rateLimit, context.CancellationToken);

        if (result.IsFailure)
        {
            throw new RpcException(new Status(StatusCode.AlreadyExists, result.Error));
        }

        return _rateLimitMapper.RateLimitToResponse(result.Value);
    }

    public override async Task<RateLimitResponse> GetLimitByRoute(RouteRequest request, ServerCallContext context)
    {
        var result = await _writerService.GetByRouteAsync(request.Route, context.CancellationToken);

        if (result.IsFailure)
        {
            throw new RpcException(new Status(StatusCode.NotFound, result.Error));
        }

        return _rateLimitMapper.RateLimitToResponse(result.Value);
    }

    public override async Task<RateLimitResponse> UpdateLimit(RateLimitRequest request, ServerCallContext context)
    {
        var rateLimit = _rateLimitMapper.RequestToRateLimit(request);
        var result = await _writerService.UpdateAsync(rateLimit, context.CancellationToken);

        if (result.IsFailure)
        {
            throw new RpcException(new Status(StatusCode.NotFound, result.Error));
        }

        return _rateLimitMapper.RateLimitToResponse(result.Value);
    }

    public override async Task<DeleteResponse> DeleteLimit(RouteRequest request, ServerCallContext context)
    {
        var result = await _writerService.DeleteAsync(request.Route, context.CancellationToken);

        if (result.IsFailure)
        {
            throw new RpcException(new Status(StatusCode.NotFound, result.Error));
        }

        return new DeleteResponse {Message = result.Value};
    }
}