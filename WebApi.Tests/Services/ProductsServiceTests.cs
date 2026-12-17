using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class ProductsServiceTests
    {
        private const int ChairId = 1;
        private const int NonExistingProductId = 99;
        private const int FurnitureCategoryId = 1;
        private const string Name = "Cha";
        private const string Description = "Wooden";
        private const int MaxPrice = 200;
        private const int MinPrice = 50;

        private static Product CreateChair() => new()
        {
            Id = ChairId,
            ProductName = "Chair",
            Description = "Wooden chair",
            Price = 100,
            CategoryId = FurnitureCategoryId,
            Category = new Category { Id = FurnitureCategoryId, CategoryName = "Furniture" }
        };

        // Get

        [Fact]
        public async Task Get_AllFilters_PassesEachFilterToRepositoryAndReturnsProducts()
        {
            // Arrange: every filter has a different value, so a swapped parameter (e.g. min and max) would not match
            int?[] categoryIds = [FurnitureCategoryId];
            var products = new List<Product> { CreateChair() };

            var mockProductsRepository = new Mock<IProductsRepository>();
            mockProductsRepository
                .Setup(x => x.Get(Name, MaxPrice, MinPrice, Description, categoryIds))
                .ReturnsAsync(products);

            var productsService = new ProductsService(mockProductsRepository.Object);

            // Act
            var result = await productsService.Get(name: Name, maxPrice: MaxPrice, minPrice: MinPrice, desc: Description, categoryIds: categoryIds);

            // Assert
            Assert.Equal(products, result);
        }

        [Fact]
        public async Task Get_NoMatchingProducts_ReturnsEmptyList()
        {
            // Arrange
            var mockProductsRepository = new Mock<IProductsRepository>();
            mockProductsRepository
                .Setup(x => x.Get(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int?[]>()))
                .ReturnsAsync(new List<Product>());

            var productsService = new ProductsService(mockProductsRepository.Object);

            // Act
            var result = await productsService.Get(name: "Sofa", maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsProduct()
        {
            // Arrange
            var product = CreateChair();

            var mockProductsRepository = new Mock<IProductsRepository>();
            mockProductsRepository.Setup(x => x.GetById(ChairId)).ReturnsAsync(product);

            var productsService = new ProductsService(mockProductsRepository.Object);

            // Act
            var result = await productsService.GetById(ChairId);

            // Assert
            Assert.Equal(product, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Arrange
            var mockProductsRepository = new Mock<IProductsRepository>();
            mockProductsRepository.Setup(x => x.GetById(NonExistingProductId)).ReturnsAsync((Product)null!);

            var productsService = new ProductsService(mockProductsRepository.Object);

            // Act
            var result = await productsService.GetById(NonExistingProductId);

            // Assert
            Assert.Null(result);
        }
    }
}
