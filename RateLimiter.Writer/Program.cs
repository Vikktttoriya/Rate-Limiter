using FluentValidation;
using MongoDB.Driver;
using RateLimiter.Writer.DataAccessLayer;
using RateLimiter.Writer.Domain.Entity;
using RateLimiter.Writer.Protos;
using RateLimiter.Writer.Repository;
using RateLimiter.Writer.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection("DatabaseOptions"));

builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var settings = builder.Configuration.GetSection("DatabaseOptions").Get<DatabaseOptions>();
    return new MongoClient(settings?.ConnectionString);
});

builder.Services.AddSingleton<MongoDbContext>();

builder.Services.AddSingleton<IWriterRepository, WriterRepository>();
builder.Services.AddSingleton<IRateLimiterWriterService, RateLimiterWriterService>();
builder.Services.AddSingleton<IValidator<RateLimit>, RateLimitValidator>();
builder.Services.AddSingleton<RateLimitMapper>();

var app = builder.Build();

app.MapGrpcService<GrpcWriterService>();

await app.RunAsync("http://*:5003");