using CSharpFunctionalExtensions;
using FluentValidation;
using UserService.Repository;

namespace UserService.Service;

public class DomainUserService : IDomainUserService
{
    private readonly IUserRepository _repository;
    private readonly IValidator<User> _validator;
    
    public DomainUserService(IUserRepository repository, IValidator<User> validator)
    {
        _repository = repository;
        _validator = validator;
    }
    
    public async Task<Result<User>> CreateUserAsync(User user, CancellationToken cancellationToken)
    {
        var result = _validator.Validate(user);
        return !result.IsValid ? Result.Failure<User>($"Wrong input parameters") : await _repository.CreateUserAsync(user, cancellationToken);
    }

    public async Task<Result<User>> GetUserByIdAsync(int id,  CancellationToken cancellationToken)
    {
        return await _repository.GetUserByIdAsync(id, cancellationToken);
    }

    public async Task<Result<User>> GetUserByNameAsync(string name, string surname, CancellationToken cancellationToken)
    {
        return await _repository.GetUserByNameAsync(name, surname, cancellationToken);
    }

    public async Task<Result<User>> UpdateUserAsync(User user, CancellationToken cancellationToken)
    {
        var result = _validator.Validate(user);
        return !result.IsValid ? Result.Failure<User>($"Wrong input parameters") : await _repository.UpdateUserAsync(user, cancellationToken);
    }

    public async Task<Result<String>> DeleteUserAsync(int id, CancellationToken cancellationToken)
    {
        return await _repository.DeleteUserAsync(id, cancellationToken);
    }
}