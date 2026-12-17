using Microsoft.EntityFrameworkCore.Storage;

namespace WebApi.Tests.TestHelpers
{
    // Every integration test runs inside its own transaction, rolled back when the test ends,
    // so a test never leaves data behind and the shared seeded data is the same for every test.
    public abstract class DatabaseTestBase : IDisposable
    {
        private readonly IDbContextTransaction transaction;

        protected DatabaseTestBase(DatabaseFixture databaseFixture)
        {
            // The context is shared by all tests, so each test starts without entities tracked by an earlier test.
            databaseFixture.Context.ChangeTracker.Clear();
            transaction = databaseFixture.Context.Database.BeginTransaction();
        }

        public void Dispose()
        {
            transaction.Rollback();
            transaction.Dispose();
        }
    }
}
