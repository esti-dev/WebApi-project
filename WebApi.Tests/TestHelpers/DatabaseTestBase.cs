using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Repository;

namespace WebApi.Tests.TestHelpers
{
    // Each integration test runs inside its own transaction, rolled back afterwards,
    // so tests never see each other's data and nothing is left in the database.
    public abstract class DatabaseTestBase : IDisposable
    {
        private readonly IDbContextTransaction transaction;

        protected DatabaseTestBase(StoreTestDatabase database)
        {
            Context = database.CreateContext();
            transaction = Context.Database.BeginTransaction();
        }

        protected storeDBContext Context { get; }

        protected async Task SaveAsync(params object[] entities)
        {
            Context.AddRange(entities);
            await Context.SaveChangesAsync();
        }

        // Forgets tracked entities, so the next query reads from the database, like a new request would.
        protected void ClearTracking() => Context.ChangeTracker.Clear();

        public void Dispose()
        {
            transaction.Rollback();
            transaction.Dispose();
            Context.Dispose();
        }
    }
}
