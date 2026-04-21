using CSharpFunctionalExtensions;
using Dapper;
using Microsoft.Extensions.Options;
using Npgsql;
using UserService.DataAccessLayer;
using UserService.Service;

namespace UserService.Repository;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;
    private readonly UserMapper _userMapper;

    public UserRepository(IOptions<DatabaseOptions> options, UserMapper userMapper)
    {
        _connectionString = options.Value.ConnectionString;
        _userMapper = userMapper;
    }

    public async Task<Result<User>> CreateUserAsync(User user, CancellationToken cancellationToken)
    {
        var userDb = _userMapper.UserToUserDb(user);
        await using var connection = new NpgsqlConnection(_connectionString);
        
        var parameters = new DynamicParameters();
        parameters.Add("p_login", userDb.Login);
        parameters.Add("p_password", userDb.Password);
        parameters.Add("p_name", userDb.Name);
        parameters.Add("p_surname", userDb.Surname);
        parameters.Add("p_age", userDb.Age);


        var exists = await connection.QuerySingleOrDefaultAsync<bool>(
            new CommandDefinition(
                "SELECT public.exists_by_login(@p_login);",
                new { p_login = userDb.Login },
                cancellationToken: cancellationToken
            )
        );

        if (exists)
        {
            return Result.Failure<User>($"User with login {userDb.Login} already exists");
        }

        var createdUserDb = await connection.QuerySingleAsync<UserDb>(
            new CommandDefinition(
                "SELECT * FROM public.create_user(@p_login, @p_password, @p_name, @p_surname, @p_age);",
                parameters,
                cancellationToken: cancellationToken
            )
        );
        var createdUser = _userMapper.UserDbToUser(createdUserDb);
        return Result.Success(createdUser);
    }
    public async Task<Result<User>> GetUserByIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        
        var createdUserDb = await connection.QuerySingleOrDefaultAsync<UserDb>(
            new CommandDefinition(
                "SELECT * FROM public.get_user_by_id(@id);",
                new { id },
                cancellationToken: cancellationToken
            )
        );

        if (createdUserDb == null)
        {
            return Result.Failure<User>($"User with id {id} doesn't exist");
        }

        var createdUser = _userMapper.UserDbToUser(createdUserDb);
        return Result.Success(createdUser);
    }
    public async Task<Result<User>> GetUserByNameAsync(string name, string surname, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        
        var createdUserDb = await connection.QuerySingleOrDefaultAsync<UserDb>(
            new CommandDefinition(
                "SELECT * FROM public.get_user_by_name(@name, @surname);",
                new { name, surname },
                cancellationToken: cancellationToken
            )
        );
        
        if (createdUserDb == null){return Result.Failure<User>($"User with name {name} {surname} doesn't exist");}

        var createdUser = _userMapper.UserDbToUser(createdUserDb);
        return Result.Success(createdUser);
    }
    public async Task<Result<User>> UpdateUserAsync(User user,  CancellationToken cancellationToken)
    {
        var userDb = _userMapper.UserToUserDb(user);
        await using var connection = new NpgsqlConnection(_connectionString);
        
        var exists = await connection.QuerySingleOrDefaultAsync<bool>(
            new CommandDefinition(
                "SELECT public.exists_by_id(@p_id);",
                new { p_id = userDb.Id },
                cancellationToken: cancellationToken
            )
        );

        if (!exists)
        {
            return Result.Failure<User>($"User with id {userDb.Id} doesn't exist");
        }
        
        var parameters = new DynamicParameters();
        parameters.Add("p_id", userDb.Id);
        parameters.Add("p_password", userDb.Password);
        parameters.Add("p_name", userDb.Name);
        parameters.Add("p_surname", userDb.Surname);
        parameters.Add("p_age", userDb.Age);

        var createdUserDb = await connection.QuerySingleOrDefaultAsync<UserDb>(
            new CommandDefinition(
                "SELECT * FROM public.update_user(@p_id, @p_password, @p_name, @p_surname, @p_age);",
                parameters,
                cancellationToken: cancellationToken
            )
        );
        
        if (createdUserDb==null)
        {
            return Result.Failure<User>($"User with id {userDb.Id} doesn't exist");
        }
        
        var createdUser = _userMapper.UserDbToUser(createdUserDb);
        return Result.Success(createdUser);
    }

    public async Task<Result<String>> DeleteUserAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        
        var exists = await connection.QuerySingleOrDefaultAsync<bool>(
            new CommandDefinition(
                "SELECT public.exists_by_id(@p_id);",
                new { p_id = id },
                cancellationToken: cancellationToken
            )
        );

        if (!exists)
        {
            return Result.Failure<String>($"User with id {id} doesn't exist");
        }
        
        await connection.ExecuteAsync(
            new CommandDefinition(
                "SELECT public.delete_user(@id);",
                new { id },
                cancellationToken: cancellationToken
            )
        );
        return Result.Success<string>("User with id {id} successfully deleted");

    }
    
}