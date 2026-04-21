using Grpc.Core;
using UserService.DataAccessLayer;
using UserService.Service;

namespace UserService.Protos;

public class GrpcUserService : UserService.UserServiceBase
{
    private readonly IDomainUserService _domainUserService;
    private readonly UserMapper _userMapper;
    
    public GrpcUserService(IDomainUserService domainUserService, UserMapper userMapper)
    {
        _domainUserService = domainUserService;
        _userMapper = userMapper;
    }

    public override async Task<UserResponse> CreateUser(CreateUserRequest request, ServerCallContext context)
    {
        var user = _userMapper.RequestToUser(request);
        var result = await _domainUserService.CreateUserAsync(user, context.CancellationToken);

        if (result.IsFailure)
        {
            throw new RpcException(new Status(StatusCode.AlreadyExists, result.Error));
        }

        return _userMapper.UserToUserResponse(result.Value);
    }
    
    public override async Task<UserResponse> GetUserById(GetUserByIdRequest request, ServerCallContext context)
    {
        var result = await _domainUserService.GetUserByIdAsync(request.Id, context.CancellationToken);
        
        if (result.IsFailure)
        {
            throw new RpcException(new Status(StatusCode.NotFound, result.Error));
        } 

        return _userMapper.UserToUserResponse(result.Value);
    }
    
    public override async Task<UserResponse> GetUserByName(GetUserByNameRequest request, ServerCallContext context)
    {
        var result = await _domainUserService.GetUserByNameAsync(request.Name, request.Surname, context.CancellationToken);
        
        if (result.IsFailure)
        {
            throw new RpcException(new Status(StatusCode.NotFound, result.Error));
        } 

        return _userMapper.UserToUserResponse(result.Value);
    }
    
    public override async Task<UserResponse> UpdateUser(UpdateUserRequest request, ServerCallContext context)
    {
        var check = await _domainUserService.GetUserByIdAsync(request.Id, context.CancellationToken);
        
        if (check.IsFailure)
        {
            throw new RpcException(new Status(StatusCode.NotFound, check.Error));
        } 

        var existing = new User(check.Value.Id, check.Value.Login, request.Password, request.Name, request.Surname, request.Age); 

        var result = await _domainUserService.UpdateUserAsync(existing, context.CancellationToken);
        
        if (result.IsFailure)
        {
            throw new RpcException(new Status(StatusCode.NotFound, result.Error));
        } 

        return _userMapper.UserToUserResponse(result.Value);
    }

    public override async Task<DeleteResponse> DeleteUser(DeleteUserRequest request, ServerCallContext context)
    {
        
        var result = await _domainUserService.DeleteUserAsync(request.Id, context.CancellationToken);
        
        if (result.IsFailure)
        {
            throw new RpcException(new Status(StatusCode.NotFound, result.Error));
        } 

        return new DeleteResponse {Message = result.Value};
    }
}