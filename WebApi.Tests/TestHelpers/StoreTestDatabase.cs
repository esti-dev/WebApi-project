using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.TestHelpers
{
    // Creates a separate SQL Server database for the integration tests and deletes it when they finish.
    // The real storeDB is never touched. The database name includes the test assembly name,
    // so it never collides with another test database.
    public sealed class StoreTestDatabase : IDisposable
    {
        private const string ConnectionStringVariable = "STORE_TEST_CONNECTION_STRING";
        private const string DefaultConnectionString =
            "Data Source=DESKTOP-4G5A9E;Initial Catalog=storeDB_Tests;Integrated Security=True;Trust Server Certificate=True";

        private readonly DbContextOptions<storeDBContext> options;

        public StoreTestDatabase()
        {
            var connectionString = new SqlConnectionStringBuilder(
                Environment.GetEnvironmentVariable(ConnectionStringVariable) ?? DefaultConnectionString);
            string assemblyName = typeof(StoreTestDatabase).Assembly.GetName().Name!.Replace('.', '_');
            connectionString.InitialCatalog = $"{connectionString.InitialCatalog}_{assemblyName}";

            options = new DbContextOptionsBuilder<storeDBContext>()
                .UseSqlServer(connectionString.ConnectionString)
                .Options;

            using storeDBContext context = CreateContext();
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        }

        public storeDBContext CreateContext() => new(options);

        public void Dispose()
        {
            using storeDBContext context = CreateContext();
            context.Database.EnsureDeleted();
        }
    }

    // All integration test classes share one database and run one after another.
    [CollectionDefinition(Name)]
    public class StoreTestDatabaseCollection : ICollectionFixture<StoreTestDatabase>
    {
        public const string Name = "Store test database";
    }
}
