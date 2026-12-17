namespace WebApi.Tests.TestHelpers
{
    // All integration test classes share one DatabaseFixture, so the test database is created once and deleted once,
    // and the classes run one after another instead of deleting each other's database.
    [CollectionDefinition(Name)]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
        public const string Name = "Database";
    }
}
