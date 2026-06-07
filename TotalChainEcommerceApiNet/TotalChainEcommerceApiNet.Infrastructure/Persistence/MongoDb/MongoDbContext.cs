using MongoDB.Driver;
using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.MongoDb;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(string connectionString, string databaseName)
    {
        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<Product> Products => _database.GetCollection<Product>("Products");
    public IMongoCollection<Category> Categories => _database.GetCollection<Category>("Categories");
    public IMongoCollection<SubCategory> SubCategories => _database.GetCollection<SubCategory>("SubCategories");
    public IMongoCollection<Reference> References => _database.GetCollection<Reference>("References");
    public IMongoCollection<Stock> Stocks => _database.GetCollection<Stock>("Stocks");
    public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
    public IMongoCollection<AuditLog> AuditLogs => _database.GetCollection<AuditLog>("AuditLogs");
    public IMongoCollection<Kardex> Kardexes => _database.GetCollection<Kardex>("Kardexes");
}
