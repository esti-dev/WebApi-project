using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private const int ChairId = 1;
        private const int NonExistingProductId = 99;
        private const int FurnitureCategoryId = 1;
        private const string ChairName = "Chair";
        private const string FurnitureCategoryName = "Furniture";
        private const decimal ChairPrice = 100;
        private const string Name = "Cha";
        private const string Description = "Wooden";
        private const int MaxPrice = 200;
        private const int MinPrice = 50;

        private readonly Mock<IProductsService> mockProductsService = new();
        private readonly ProductsController productsController;

        public ProductsControllerTests()
        {
            productsController = new ProductsController(mockProductsService.Object, MapperFactory.Create());
        }

        private static Product CreateChair() => new()
        {
            Id = ChairId,
            ProductName = ChairName,
            Description = "Wooden chair",
            Price = ChairPrice,
            CategoryId = FurnitureCategoryId,
            Category = new Category { Id = FurnitureCategoryId, CategoryName = FurnitureCategoryName }
        };

        private static ProductDTO CreateChairDto() => new(ChairId, ChairName, FurnitureCategoryName, ChairPrice);

        private void SetupGetReturns(IEnumerable<Product>? products) =>
            mockProductsService
                .Setup(x => x.Get(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int?[]>()))
                .ReturnsAsync(products!);

        // Get: result

        [Fact]
        public async Task Get_ProductsFound_ReturnsOkWithProductDtos()
        {
            // Arrange
            SetupGetReturns(new List<Product> { CreateChair() });

            // Act
            var result = await productsController.Get(name: null, maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var productDtos = Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(okResult.Value);
            Assert.Equal([CreateChairDto()], productDtos);
        }

        [Fact]
        public async Task Get_NoMatchingProducts_ReturnsOkWithEmptyList()
        {
            // Arrange
            SetupGetReturns(new List<Product>());

            // Act
            var result = await productsController.Get(name: "Sofa", maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var productDtos = Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(okResult.Value);
            Assert.Empty(productDtos);
        }

        // Get: null from the service

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNoContent()
        {
            // Arrange
            SetupGetReturns(null);

            // Act
            var result = await productsController.Get(name: null, maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }

        // Get: filters

        [Fact]
        public async Task Get_AllFilters_PassesEachFilterToService()
        {
            // Arrange: every filter has a different value, so a swapped parameter (e.g. min and max) would not match
            int?[] categoryIds = [FurnitureCategoryId];
            SetupGetReturns(new List<Product>());

            // Act
            await productsController.Get(name: Name, maxPrice: MaxPrice, minPrice: MinPrice, desc: Description, categoryIds: categoryIds);

            // Assert
            mockProductsService.Verify(x => x.Get(Name, MaxPrice, MinPrice, Description, categoryIds), Times.Once);
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsProductDto()
        {
            // Arrange
            mockProductsService.Setup(x => x.GetById(ChairId)).ReturnsAsync(CreateChair());

            // Act
            var result = await productsController.Get(ChairId);

            // Assert
            Assert.Equal(CreateChairDto(), result.Value);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNoContent()
        {
            // Arrange
            mockProductsService.Setup(x => x.GetById(NonExistingProductId)).ReturnsAsync((Product)null!);

            // Act
            var result = await productsController.Get(NonExistingProductId);

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }
    }
}
