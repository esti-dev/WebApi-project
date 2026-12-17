using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(DatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class CategoryRepositoryIntegrationTests : DatabaseTestBase
    {
        private readonly storeDBContext _dbContext;
        private readonly CategoryRepository _categoryRepository;
        private readonly DatabaseFixture _databaseFixture;

        public CategoryRepositoryIntegrationTests(DatabaseFixture databaseFixture) : base(databaseFixture)
        {
            _databaseFixture = databaseFixture;
            _dbContext = databaseFixture.Context;
            _categoryRepository = new CategoryRepository(_dbContext);
        }

        // Get

        [Fact]
        public async Task Get_ReturnsAllSeededCategories()
        {
            // Arrange: Garden has no products, and must still be returned
            int[] expectedIds =
            [
                _databaseFixture.FurnitureCategory.Id,
                _databaseFixture.KitchenCategory.Id,
                _databaseFixture.EmptyCategory.Id
            ];

            // Act
            var result = await _categoryRepository.Get();

            // Assert: the repository doesn't sort, so the order isn't checked
            Assert.Equal(expectedIds.Order(), result.Select(category => category.Id).Order());
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            // Arrange: rows that point to categories are deleted first; the test's rollback brings everything back
            await _dbContext.OrderItems.ExecuteDeleteAsync();
            await _dbContext.Products.ExecuteDeleteAsync();
            await _dbContext.Categories.ExecuteDeleteAsync();

            // Act
            var result = await _categoryRepository.Get();

            // Assert
            Assert.Empty(result);
        }
    }
}
