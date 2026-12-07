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
        private const int ExistingProductId = 1;
        private const int MissingProductId = 99;
        private const int CategoryId = 2;
        private const string CategoryName = "run";
        private const string ProductName = "sport shirt";
        private const decimal Price = 100m;

        private readonly Mock<IProductsService> productsServiceMock = new();
        private readonly ProductsController controller;

        public ProductsControllerTests()
        {
            controller = new ProductsController(productsServiceMock.Object, MapperFactory.Create());
        }

        // ---------- GET api/Products ----------

        [Fact]
        public async Task Get_ProductsExist_ReturnsOkWithProductDtos()
        {
            SetupSearchResult(new List<Product> { CreateProduct(1), CreateProduct(2) });

            ActionResult<IEnumerable<ProductDTO>> result = await controller.Get(null, null, null, null, []);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            IEnumerable<ProductDTO> productDtos = Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(ok.Value);
            Assert.Equal(new[] { 1, 2 }, productDtos.Select(product => product.Id));
        }

        [Fact]
        public async Task Get_ProductWithCategory_MapsCategoryName()
        {
            SetupSearchResult(new List<Product> { CreateProduct(ExistingProductId) });

            ActionResult<IEnumerable<ProductDTO>> result = await controller.Get(null, null, null, null, []);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            ProductDTO productDto = Assert.Single(Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(ok.Value));
            Assert.Equal(new ProductDTO(ExistingProductId, ProductName, CategoryName, Price), productDto);
        }

        [Fact]
        public async Task Get_WithFilters_PassesFiltersToService()
        {
            const string name = "shirt";
            const int maxPrice = 200;
            const int minPrice = 50;
            const string description = "Tshirt";
            int?[] categoryIds = [CategoryId, 5];
            SetupSearchResult(new List<Product>());

            await controller.Get(name, maxPrice, minPrice, description, categoryIds);

            productsServiceMock.Verify(service =>
                service.Get(name, maxPrice, minPrice, description, categoryIds), Times.Once);
        }

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNoContent()
        {
            SetupSearchResult(null!);

            ActionResult<IEnumerable<ProductDTO>> result = await controller.Get(null, null, null, null, []);

            Assert.IsType<NoContentResult>(result.Result);
        }

        // ---------- GET api/Products/{id} ----------

        [Fact]
        public async Task GetById_ProductExists_ReturnsProductDto()
        {
            productsServiceMock.Setup(service => service.GetById(ExistingProductId))
                .ReturnsAsync(CreateProduct(ExistingProductId));

            ActionResult<ProductDTO> result = await controller.Get(ExistingProductId);

            ProductDTO productDto = Assert.IsType<ProductDTO>(result.Value);
            Assert.Equal(ExistingProductId, productDto.Id);
            Assert.Equal(ProductName, productDto.ProductName);
        }

        [Fact]
        public async Task GetById_ProductNotFound_ReturnsNoContent()
        {
            productsServiceMock.Setup(service => service.GetById(MissingProductId)).ReturnsAsync((Product)null!);

            ActionResult<ProductDTO> result = await controller.Get(MissingProductId);

            Assert.IsType<NoContentResult>(result.Result);
        }

        // ---------- helpers ----------

        private void SetupSearchResult(IEnumerable<Product> products) =>
            productsServiceMock
                .Setup(service => service.Get(
                    It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int?[]>()))
                .ReturnsAsync(products);

        private static Product CreateProduct(int id) => new()
        {
            Id = id,
            ProductName = ProductName,
            Price = Price,
            CategoryId = CategoryId,
            Category = new Category { Id = CategoryId, CategoryName = CategoryName }
        };
    }
}
