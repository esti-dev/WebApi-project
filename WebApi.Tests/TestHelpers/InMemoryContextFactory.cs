using Microsoft.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.TestHelpers
{
    public static class InMemoryContextFactory
    {
        // A new, empty database for every call, so tests never share data.
        public static storeDBContext Create() =>
            new(new DbContextOptionsBuilder<storeDBContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);
    }
}
