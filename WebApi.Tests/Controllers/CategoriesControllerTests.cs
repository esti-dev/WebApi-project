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
        private readonly Mock<ICategoriesService> categoriesServiceMock = new();
        private readonly CategoriesController controller;

        public CategoriesControllerTests()
        {
            controller = new CategoriesController(categoriesServiceMock.Object, MapperFactory.Create());
        }

        // ---------- GET api/Categories ----------

        [Fact]
        public async Task Get_CategoriesExist_ReturnsOkWithCategoryDtos()
        {
            List<Category> categories =
            [
                new() { Id = 2, CategoryName = "run" },
                new() { Id = 5, CategoryName = "swim" }
            ];
            categoriesServiceMock.Setup(service => service.Get()).ReturnsAsync(categories);

            ActionResult<IEnumerable<CategoryDTO>> result = await controller.Get();

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            IEnumerable<CategoryDTO> categoryDtos = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value);
            Assert.Collection(categoryDtos,
                category => Assert.Equal(new CategoryDTO(2, "run"), category),
                category => Assert.Equal(new CategoryDTO(5, "swim"), category));
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsOkWithEmptyList()
        {
            categoriesServiceMock.Setup(service => service.Get()).ReturnsAsync(new List<Category>());

            ActionResult<IEnumerable<CategoryDTO>> result = await controller.Get();

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value));
        }
    }
}
