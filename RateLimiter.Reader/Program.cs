using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RateLimiter.Reader.Controllers;
using RateLimiter.Reader.DataAccessLayer;
using RateLimiter.Reader.Repository;
using RateLimiter.Reader.Service;
using RateLimitMapper = RateLimiter.Reader.Models.RateLimitMapper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection("DatabaseOptions"));

builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var options = serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
    return new MongoClient(options.ConnectionString);
});

builder.Services.AddSingleton<MongoDbContext>();

builder.Services.AddSingleton<RateLimitMapper>();
builder.Services.AddSingleton<IReaderRepository, ReaderRepository>();
builder.Services.AddSingleton<IRateLimiterReaderService, RateLimiterReaderService>();
builder.Services.AddHostedService<ReaderHostedService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<ReaderGrpcController>();

await app.RunAsync("http://*:5001");