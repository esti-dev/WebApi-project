using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class CategoriesServiceTests
    {
        // Get

        [Fact]
        public async Task Get_CategoriesExist_ReturnsCategories()
        {
            // Arrange
            var categories = new List<Category>
            {
                new() { Id = 1, CategoryName = "Furniture" },
                new() { Id = 2, CategoryName = "Kitchen" }
            };

            var mockCategoriesRepository = new Mock<ICategoriesRepository>();
            mockCategoriesRepository.Setup(x => x.Get()).ReturnsAsync(categories);

            var categoriesService = new CategoriesService(mockCategoriesRepository.Object);

            // Act
            var result = await categoriesService.Get();

            // Assert
            Assert.Equal(categories, result);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            // Arrange
            var mockCategoriesRepository = new Mock<ICategoriesRepository>();
            mockCategoriesRepository.Setup(x => x.Get()).ReturnsAsync(new List<Category>());

            var categoriesService = new CategoriesService(mockCategoriesRepository.Object);

            // Act
            var result = await categoriesService.Get();

            // Assert
            Assert.Empty(result);
        }
    }
}
