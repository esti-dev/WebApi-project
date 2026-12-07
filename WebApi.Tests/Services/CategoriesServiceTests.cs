using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class CategoriesServiceTests
    {
        private readonly Mock<ICategoriesRepository> categoriesRepositoryMock = new();
        private readonly CategoriesService service;

        public CategoriesServiceTests()
        {
            service = new CategoriesService(categoriesRepositoryMock.Object);
        }

        // ---------- Get ----------

        [Fact]
        public async Task Get_CategoriesExist_ReturnsCategoriesFromRepository()
        {
            List<Category> categories =
            [
                new() { Id = 2, CategoryName = "run" },
                new() { Id = 5, CategoryName = "swim" }
            ];
            categoriesRepositoryMock.Setup(repository => repository.Get()).ReturnsAsync(categories);

            IEnumerable<Category> result = await service.Get();

            Assert.Same(categories, result);
        }
    }
}
