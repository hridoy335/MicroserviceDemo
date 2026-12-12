using MongoDB.Driver;
using MongoRepo.Context;

namespace Catalog.API.Context
{
    public class CatalogDbContext : ApplicationDbContext
    {
        static IConfiguration configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: true, reloadOnChange: true).Build();
        static string connectionString = configuration.GetConnectionString("Catalog.API.Connection");
        static string databaseName = configuration.GetSection("DatabaseName").Value;
        public CatalogDbContext() : base(connectionString, databaseName)
        {
        }
    }
}
