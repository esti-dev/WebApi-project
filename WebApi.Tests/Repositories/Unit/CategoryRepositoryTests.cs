using Entities;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Unit
{
    public class CategoryRepositoryTests : IDisposable
    {
        private readonly storeDBContext context = InMemoryContextFactory.Create();
        private readonly CategoryRepository repository;

        public CategoryRepositoryTests()
        {
            repository = new CategoryRepository(context);
        }

        // ---------- Get ----------

        [Fact]
        public async Task Get_CategoriesExist_ReturnsAll()
        {
            context.Categories.AddRange(
                new Category { Id = 1, CategoryName = "run" },
                new Category { Id = 2, CategoryName = "swim" });
            await context.SaveChangesAsync();

            IEnumerable<Category> result = await repository.Get();

            Assert.Equal(new[] { "run", "swim" }, result.Select(category => category.CategoryName).Order());
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmpty()
        {
            IEnumerable<Category> result = await repository.Get();

            Assert.Empty(result);
        }

        public void Dispose() => context.Dispose();
    }
}
