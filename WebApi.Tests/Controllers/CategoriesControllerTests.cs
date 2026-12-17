using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Controllers
{
    public class CategoriesControllerTests
    {
        private readonly Mock<ICategoriesService> mockCategoriesService = new();
        private readonly CategoriesController categoriesController;

        public CategoriesControllerTests()
        {
            categoriesController = new CategoriesController(mockCategoriesService.Object, MapperFactory.Create());
        }

        // Get

        [Fact]
        public async Task Get_CategoriesExist_ReturnsOkWithCategoryDtos()
        {
            // Arrange
            var categories = new List<Category>
            {
                new() { Id = 1, CategoryName = "Furniture" },
                new() { Id = 2, CategoryName = "Kitchen" }
            };
            mockCategoriesService.Setup(x => x.Get()).ReturnsAsync(categories);

            // Act
            var result = await categoriesController.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var categoryDtos = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(okResult.Value);
            Assert.Equal([new CategoryDTO(1, "Furniture"), new CategoryDTO(2, "Kitchen")], categoryDtos);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsOkWithEmptyList()
        {
            // Arrange
            mockCategoriesService.Setup(x => x.Get()).ReturnsAsync(new List<Category>());

            // Act
            var result = await categoriesController.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var categoryDtos = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(okResult.Value);
            Assert.Empty(categoryDtos);
        }
    }
}
