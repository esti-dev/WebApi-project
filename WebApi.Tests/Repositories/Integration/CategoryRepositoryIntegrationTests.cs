using Entities;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(StoreTestDatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class CategoryRepositoryIntegrationTests : DatabaseTestBase
    {
        private readonly CategoryRepository repository;

        public CategoryRepositoryIntegrationTests(StoreTestDatabase database) : base(database)
        {
            repository = new CategoryRepository(Context);
        }

        // ---------- Get ----------

        [Fact]
        public async Task Get_CategoriesSaved_ReadsThemFromDatabase()
        {
            await SaveAsync(
                new Category { CategoryName = "run" },
                new Category { CategoryName = "swim" });
            ClearTracking();

            IEnumerable<Category> result = await repository.Get();

            Assert.Equal(new[] { "run", "swim" }, result.Select(category => category.CategoryName).Order());
        }
    }
}
