using Entities;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(StoreTestDatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class ProductsRepositoryIntegrationTests : DatabaseTestBase
    {
        private readonly ProductsRepository repository;
        private readonly Category runCategory = new() { CategoryName = "run" };
        private readonly Category swimCategory = new() { CategoryName = "swim" };

        public ProductsRepositoryIntegrationTests(StoreTestDatabase database) : base(database)
        {
            repository = new ProductsRepository(Context);
        }

        // ---------- Get ----------

        [Fact]
        public async Task Get_AllFiltersCombined_ReturnsMatchingProducts()
        {
            Product shirt = CreateProduct("sport shirt", runCategory, 100m, "Tshirt");
            await SaveAsync(
                shirt,
                CreateProduct("running shoes", runCategory, 250m, "Shoes"),
                CreateProduct("swim shirt", swimCategory, 90m, "Tshirt"));
            ClearTracking();

            IEnumerable<Product> result = await repository.Get(
                "shirt", maxPrice: 150, minPrice: 50, "Tshirt", [runCategory.Id]);

            Product product = Assert.Single(result);
            Assert.Equal(shirt.Id, product.Id);
            Assert.Equal("run", product.Category.CategoryName);
        }

        [Fact]
        public async Task Get_NameInDifferentCase_ReturnsProduct()
        {
            await SaveAsync(CreateProduct("sport shirt", runCategory, 100m, "Tshirt"));
            ClearTracking();

            IEnumerable<Product> result = await repository.Get("SPORT", null, null, null, []);

            Assert.Single(result);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_Price_KeepsDecimalPrecision()
        {
            Product product = CreateProduct("sport shirt", runCategory, 99.9999m, "Tshirt");
            await SaveAsync(product);
            ClearTracking();

            Product result = await repository.GetById(product.Id);

            Assert.Equal(99.9999m, result.Price);
        }

        // ---------- helpers ----------

        private static Product CreateProduct(string name, Category category, decimal price, string description) => new()
        {
            ProductName = name,
            Category = category,
            Price = price,
            Description = description
        };
    }
}
