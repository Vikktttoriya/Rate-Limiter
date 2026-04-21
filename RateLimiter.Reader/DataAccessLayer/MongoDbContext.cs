using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RateLimiter.Reader.Models;

namespace RateLimiter.Reader.DataAccessLayer;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    public MongoDbContext(IMongoClient mongoClient, IOptions<DatabaseOptions> options){
        _database=mongoClient.GetDatabase(options.Value.DatabaseName);
    }
    public IMongoCollection<RateLimitDb> RateLimits =>
        _database.GetCollection<RateLimitDb>("rate_limits");
}