using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.Repositories.Unit
{
    public class ProductsRepositoryUnitTests
    {
        private const int FurnitureCategoryId = 1;
        private const int KitchenCategoryId = 2;
        private const int EmptyCategoryId = 3;

        private const int ChairId = 1;
        private const int TableId = 2;
        private const int CupId = 3;
        private const int PlateId = 4;
        private const int NonExistingProductId = 99;

        // Chair: "Wooden chair", 100, Furniture | Table: "Wooden table", 300, Furniture
        // Cup:   "Glass cup",     20, Kitchen   | Plate: "Glass plate",   50, Kitchen
        private static List<Product> CreateProducts()
        {
            var furniture = new Category { Id = FurnitureCategoryId, CategoryName = "Furniture" };
            var kitchen = new Category { Id = KitchenCategoryId, CategoryName = "Kitchen" };

            return new List<Product>
            {
                new() { Id = ChairId, ProductName = "Chair", Description = "Wooden chair", Price = 100, CategoryId = FurnitureCategoryId, Category = furniture },
                new() { Id = TableId, ProductName = "Table", Description = "Wooden table", Price = 300, CategoryId = FurnitureCategoryId, Category = furniture },
                new() { Id = CupId, ProductName = "Cup", Description = "Glass cup", Price = 20, CategoryId = KitchenCategoryId, Category = kitchen },
                new() { Id = PlateId, ProductName = "Plate", Description = "Glass plate", Price = 50, CategoryId = KitchenCategoryId, Category = kitchen }
            };
        }

        private static ProductsRepository CreateRepository(List<Product> products)
        {
            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(x => x.Products).ReturnsDbSet(products);
            return new ProductsRepository(mockContext.Object);
        }

        // Get: no filters

        [Fact]
        public async Task Get_NoFilters_ReturnsAllProductsOrderedByPrice()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Equal([CupId, PlateId, ChairId, TableId], result.Select(product => product.Id));
        }

        [Fact]
        public async Task Get_NoProducts_ReturnsEmptyList()
        {
            // Arrange
            var productsRepository = CreateRepository(new List<Product>());

            // Act
            var result = await productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // Get: name alone

        [Fact]
        public async Task Get_ByName_ReturnsOnlyMatchingProducts()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: "Cha", maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Equal([ChairId], result.Select(product => product.Id));
        }

        [Fact]
        public async Task Get_ByNameNoMatch_ReturnsEmptyList()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: "Sofa", maxPrice: null, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // Get: description alone

        [Fact]
        public async Task Get_ByDescription_ReturnsOnlyMatchingProducts()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: "Wooden", categoryIds: []);

            // Assert
            Assert.Equal([ChairId, TableId], result.Select(product => product.Id));
        }

        [Fact]
        public async Task Get_ByDescriptionNoMatch_ReturnsEmptyList()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: "Metal", categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // Get: min price alone

        [Fact]
        public async Task Get_ByMinPrice_ReturnsProductsFromMinPriceInclusive()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: null, maxPrice: null, minPrice: 100, desc: null, categoryIds: []);

            // Assert
            Assert.Equal([ChairId, TableId], result.Select(product => product.Id));
        }

        [Fact]
        public async Task Get_MinPriceAboveAllProducts_ReturnsEmptyList()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: null, maxPrice: null, minPrice: 1000, desc: null, categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // Get: max price alone

        [Fact]
        public async Task Get_ByMaxPrice_ReturnsProductsUpToMaxPriceInclusive()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: null, maxPrice: 50, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Equal([CupId, PlateId], result.Select(product => product.Id));
        }

        [Fact]
        public async Task Get_MaxPriceBelowAllProducts_ReturnsEmptyList()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: null, maxPrice: 10, minPrice: null, desc: null, categoryIds: []);

            // Assert
            Assert.Empty(result);
        }

        // Get: categories alone

        [Fact]
        public async Task Get_ByCategoryIds_ReturnsOnlyProductsInThoseCategories()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: null, categoryIds: [KitchenCategoryId]);

            // Assert
            Assert.Equal([CupId, PlateId], result.Select(product => product.Id));
        }

        [Fact]
        public async Task Get_ByCategoryIdWithNoProducts_ReturnsEmptyList()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: null, maxPrice: null, minPrice: null, desc: null, categoryIds: [EmptyCategoryId]);

            // Assert
            Assert.Empty(result);
        }

        // Get: all filters together

        [Fact]
        public async Task Get_AllFilters_ReturnsOnlyProductMatchingAll()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.Get(name: "Cha", maxPrice: 200, minPrice: 50, desc: "Wooden", categoryIds: [FurnitureCategoryId]);

            // Assert
            Assert.Equal([ChairId], result.Select(product => product.Id));
        }

        [Fact]
        public async Task Get_AllFiltersOneDoesNotMatch_ReturnsEmptyList()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act: every filter matches the chair except the category, so the filters are combined with AND
            var result = await productsRepository.Get(name: "Cha", maxPrice: 200, minPrice: 50, desc: "Wooden", categoryIds: [KitchenCategoryId]);

            // Assert
            Assert.Empty(result);
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsProduct()
        {
            // Arrange
            var products = CreateProducts();
            var product = products.First(product => product.Id == ChairId);
            var productsRepository = CreateRepository(products);

            // Act
            var result = await productsRepository.GetById(ChairId);

            // Assert
            Assert.Equal(product, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Arrange
            var productsRepository = CreateRepository(CreateProducts());

            // Act
            var result = await productsRepository.GetById(NonExistingProductId);

            // Assert
            Assert.Null(result);
        }
    }
}
