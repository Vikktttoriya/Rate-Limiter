using FluentValidation;
using UserService.DataAccessLayer;
using UserService.Protos;
using UserService.Repository;
using UserService.Service;
using UserMapper = UserService.DataAccessLayer.UserMapper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection("DatabaseOptions"));

builder.Services.AddSingleton<IUserRepository, UserRepository>();

builder.Services.AddSingleton<IDomainUserService, DomainUserService>();
builder.Services.AddSingleton<IValidator<User>, UserValidator>();
builder.Services.AddSingleton<UserMapper>();



var app = builder.Build();

app.MapGrpcService<GrpcUserService>();

await app.RunAsync("http://*:5002");