using Entities;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.Repositories.Unit
{
    public class CategoryRepositoryUnitTests
    {
        private static List<Category> CreateCategories() => new()
        {
            new() { Id = 1, CategoryName = "Furniture" },
            new() { Id = 2, CategoryName = "Kitchen" },
            new() { Id = 3, CategoryName = "Garden" }
        };

        private static CategoryRepository CreateRepository(List<Category> categories)
        {
            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(x => x.Categories).ReturnsDbSet(categories);
            return new CategoryRepository(mockContext.Object);
        }

        // Get

        [Fact]
        public async Task Get_CategoriesExist_ReturnsAllCategories()
        {
            // Arrange
            var categories = CreateCategories();
            var categoryRepository = CreateRepository(categories);

            // Act
            var result = await categoryRepository.Get();

            // Assert
            Assert.Equal(categories, result);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            // Arrange
            var categoryRepository = CreateRepository(new List<Category>());

            // Act
            var result = await categoryRepository.Get();

            // Assert
            Assert.Empty(result);
        }
    }
}
