using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(DatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class ProductsRepositoryIntegrationTests : DatabaseTestBase
    {
        private const int NonExistingProductId = 999999;

        private readonly storeDBContext _dbContext;
        private readonly ProductsRepository _productsRepository;
        private readonly DatabaseFixture _databaseFixture;

        public ProductsRepositoryIntegrationTests(DatabaseFixture databaseFixture) : base(databaseFixture)
        {
            _databaseFixture = databaseFixture;
            _dbContext = databaseFixture.Context;
            _productsRepository = new ProductsRepository(_dbContext);
        }

        private static IEnumerable<int> Ids(IEnumerable<Product> products) => products.Select(product => product.Id);

        // Get: no filters

        [Fact]
        public async Task Get_NoFilters_ReturnsAllProductsOrderedByPrice()
        {
            // Arrange
            int[] expectedIds = [_databaseFixture.Cup.Id, _databaseFixture.Plate.Id, _databaseFixture.Chair.Id, _databaseFixture.Table.Id];

            // Act
            var result = await _productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Equal(expectedIds, Ids(result));
        }

        [Fact]
        public async Task Get_NoProducts_ReturnsEmptyList()
        {
            // Arrange: the order items that point to products are deleted first; the test's rollback brings everything back
            await _dbContext.OrderItems.ExecuteDeleteAsync();
            await _dbContext.Products.ExecuteDeleteAsync();

            // Act
            var result = await _productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // Get: name alone

        [Fact]
        public async Task Get_ByName_ReturnsOnlyMatchingProducts()
        {
            // Arrange
            var name = "Cha";

            // Act
            var result = await _productsRepository.Get(name: name, maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Equal([_databaseFixture.Chair.Id], Ids(result));
        }

        [Fact]
        public async Task Get_ByNameNoMatch_ReturnsEmptyList()
        {
            // Arrange
            var name = "Sofa";

            // Act
            var result = await _productsRepository.Get(name: name, maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // Get: description alone

        [Fact]
        public async Task Get_ByDescription_ReturnsOnlyMatchingProducts()
        {
            // Arrange
            var description = "Wooden";

            // Act
            var result = await _productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: description, categoryIds: []);

            // Assert
            Assert.Equal([_databaseFixture.Chair.Id, _databaseFixture.Table.Id], Ids(result));
        }

        [Fact]
        public async Task Get_ByDescriptionNoMatch_ReturnsEmptyList()
        {
            // Arrange
            var description = "Metal";

            // Act
            var result = await _productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: description, categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // Get: min price alone

        [Fact]
        public async Task Get_ByMinPrice_ReturnsProductsFromMinPriceInclusive()
        {
            // Arrange
            var minPrice = 100;

            // Act
            var result = await _productsRepository.Get(name: null, maxPrice: null, minPrice: minPrice, desc: null, categoryIds: []);

            // Assert
            Assert.Equal([_databaseFixture.Chair.Id, _databaseFixture.Table.Id], Ids(result));
        }

        [Fact]
        public async Task Get_MinPriceAboveAllProducts_ReturnsEmptyList()
        {
            // Arrange
            var minPrice = 1000;

            // Act
            var result = await _productsRepository.Get(name: null, maxPrice: null, minPrice: minPrice, desc: null, categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // Get: max price alone

        [Fact]
        public async Task Get_ByMaxPrice_ReturnsProductsUpToMaxPriceInclusive()
        {
            // Arrange
            var maxPrice = 50;

            // Act
            var result = await _productsRepository.Get(name: null, maxPrice: maxPrice, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Equal([_databaseFixture.Cup.Id, _databaseFixture.Plate.Id], Ids(result));
        }

        [Fact]
        public async Task Get_MaxPriceBelowAllProducts_ReturnsEmptyList()
        {
            // Arrange
            var maxPrice = 10;

            // Act
            var result = await _productsRepository.Get(name: null, maxPrice: maxPrice, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // Get: categories alone

        [Fact]
        public async Task Get_ByCategoryIds_ReturnsOnlyProductsInThoseCategories()
        {
            // Arrange
            int?[] categoryIds = [_databaseFixture.KitchenCategory.Id];

            // Act
            var result = await _productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: null, categoryIds: categoryIds);

            // Assert
            Assert.Equal([_databaseFixture.Cup.Id, _databaseFixture.Plate.Id], Ids(result));
        }

        [Fact]
        public async Task Get_ByCategoryIdWithNoProducts_ReturnsEmptyList()
        {
            // Arrange
            int?[] categoryIds = [_databaseFixture.EmptyCategory.Id];

            // Act
            var result = await _productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: null, categoryIds: categoryIds);

            // Assert
            Assert.Empty(result);
        }

        // Get: all filters together

        [Fact]
        public async Task Get_AllFilters_ReturnsOnlyProductMatchingAll()
        {
            // Arrange
            int?[] categoryIds = [_databaseFixture.FurnitureCategory.Id];

            // Act
            var result = await _productsRepository.Get(name: "Cha", maxPrice: 200, minPrice: 50, desc: "Wooden", categoryIds: categoryIds);

            // Assert
            Assert.Equal([_databaseFixture.Chair.Id], Ids(result));
        }

        [Fact]
        public async Task Get_AllFiltersOneDoesNotMatch_ReturnsEmptyList()
        {
            // Arrange: every filter matches the chair except the category, so the filters are combined with AND
            int?[] categoryIds = [_databaseFixture.KitchenCategory.Id];

            // Act
            var result = await _productsRepository.Get(name: "Cha", maxPrice: 200, minPrice: 50, desc: "Wooden", categoryIds: categoryIds);

            // Assert
            Assert.Empty(result);
        }

        // Get: what only a real database shows

        [Fact]
        public async Task Get_ByNameDifferentCase_ReturnsMatchingProducts()
        {
            // Arrange: SQL Server compares text without case
            var name = "chair";

            // Act
            var result = await _productsRepository.Get(name: name, maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Equal([_databaseFixture.Chair.Id], Ids(result));
        }

        [Fact]
        public async Task Get_Products_IncludesCategory()
        {
            // Arrange
            var name = "Chair";

            // Act
            var result = await _productsRepository.Get(name: name, maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            var product = Assert.Single(result);
            Assert.NotNull(product.Category);
            Assert.Equal(_databaseFixture.FurnitureCategory.CategoryName, product.Category.CategoryName);
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsProduct()
        {
            // Arrange
            var productId = _databaseFixture.Chair.Id;

            // Act
            var result = await _productsRepository.GetById(productId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(_databaseFixture.Chair.ProductName, result.ProductName);
        }

        [Fact]
        public async Task GetById_ExistingId_IncludesCategory()
        {
            // Arrange
            var productId = _databaseFixture.Chair.Id;

            // Act
            var result = await _productsRepository.GetById(productId);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Category);
            Assert.Equal(_databaseFixture.FurnitureCategory.CategoryName, result.Category.CategoryName);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Arrange
            var productId = NonExistingProductId;

            // Act
            var result = await _productsRepository.GetById(productId);

            // Assert
            Assert.Null(result);
        }
    }
}
