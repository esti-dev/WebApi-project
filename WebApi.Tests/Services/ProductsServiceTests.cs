using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class ProductsServiceTests
    {
        private const int ProductId = 1;

        private readonly Mock<IProductsRepository> productsRepositoryMock = new();
        private readonly ProductsService service;

        public ProductsServiceTests()
        {
            service = new ProductsService(productsRepositoryMock.Object);
        }

        // ---------- Get ----------

        [Fact]
        public async Task Get_WithFilters_PassesFiltersToRepository()
        {
            const string name = "shirt";
            const int maxPrice = 200;
            const int minPrice = 50;
            const string description = "Tshirt";
            int?[] categoryIds = [2, 5];
            productsRepositoryMock
                .Setup(repository => repository.Get(name, maxPrice, minPrice, description, categoryIds))
                .ReturnsAsync(new List<Product>());

            await service.Get(name, maxPrice, minPrice, description, categoryIds);

            productsRepositoryMock.Verify(repository =>
                repository.Get(name, maxPrice, minPrice, description, categoryIds), Times.Once);
        }

        [Fact]
        public async Task Get_ProductsExist_ReturnsProductsFromRepository()
        {
            List<Product> products = [CreateProduct(1), CreateProduct(2)];
            productsRepositoryMock
                .Setup(repository => repository.Get(
                    It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int?[]>()))
                .ReturnsAsync(products);

            IEnumerable<Product> result = await service.Get(null, null, null, null, []);

            Assert.Same(products, result);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_ProductExists_ReturnsProduct()
        {
            Product product = CreateProduct(ProductId);
            productsRepositoryMock.Setup(repository => repository.GetById(ProductId)).ReturnsAsync(product);

            Product result = await service.GetById(ProductId);

            Assert.Same(product, result);
        }

        // ---------- helpers ----------

        private static Product CreateProduct(int id) => new()
        {
            Id = id,
            ProductName = "sport shirt",
            Price = 100m,
            CategoryId = 2
        };
    }
}
