using CSharpFunctionalExtensions;
using UserService.Service;

namespace UserService.Repository;

public interface IUserRepository
{
    Task<Result<User>> CreateUserAsync(User user, CancellationToken cancellationToken);
    Task<Result<User>> GetUserByIdAsync(int id, CancellationToken cancellationToken);
    Task<Result<User>> GetUserByNameAsync(string name, string surname,  CancellationToken cancellationToken);
    Task<Result<User>> UpdateUserAsync(User user,  CancellationToken cancellationToken);
    Task<Result<String>> DeleteUserAsync(int id,  CancellationToken cancellationToken);
}