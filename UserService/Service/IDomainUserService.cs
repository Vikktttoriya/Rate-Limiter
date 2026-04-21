using CSharpFunctionalExtensions;

namespace UserService.Service;

public interface IDomainUserService
{
    Task<Result<User>> CreateUserAsync(User user, CancellationToken cancellationToken);
    Task<Result<User>> GetUserByIdAsync(int id, CancellationToken cancellationToken);
    Task<Result<User>> GetUserByNameAsync(string name, string surname, CancellationToken cancellationToken);
    Task<Result<User>> UpdateUserAsync(User user, CancellationToken cancellationToken);
    Task<Result<string>> DeleteUserAsync(int id, CancellationToken cancellationToken);
}