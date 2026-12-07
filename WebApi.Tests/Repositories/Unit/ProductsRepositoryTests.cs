using Entities;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Unit
{
    public class ProductsRepositoryTests : IDisposable
    {
        private const int RunCategoryId = 1;
        private const int SwimCategoryId = 2;
        private const int ShirtId = 1;
        private const int ShoesId = 2;
        private const int SwimsuitId = 3;
        private const int MissingProductId = 99;

        private readonly storeDBContext context = InMemoryContextFactory.Create();
        private readonly ProductsRepository repository;

        public ProductsRepositoryTests()
        {
            repository = new ProductsRepository(context);
            SeedProducts();
        }

        // ---------- Get ----------

        [Fact]
        public async Task Get_NoFilters_ReturnsAllOrderedByPrice()
        {
            IEnumerable<Product> result = await repository.Get(null, null, null, null, []);

            Assert.Equal(new[] { SwimsuitId, ShirtId, ShoesId }, ProductIds(result));
        }

        [Fact]
        public async Task Get_ByName_ReturnsMatchingProducts()
        {
            IEnumerable<Product> result = await repository.Get("shirt", null, null, null, []);

            Assert.Equal(new[] { ShirtId }, ProductIds(result));
        }

        [Fact]
        public async Task Get_ByDescription_ReturnsMatchingProducts()
        {
            IEnumerable<Product> result = await repository.Get(null, null, null, "Shoes", []);

            Assert.Equal(new[] { ShoesId }, ProductIds(result));
        }

        [Fact]
        public async Task Get_ByPriceRange_IncludesBoundaryPrices()
        {
            IEnumerable<Product> result = await repository.Get(null, maxPrice: 100, minPrice: 80, null, []);

            Assert.Equal(new[] { SwimsuitId, ShirtId }, ProductIds(result));
        }

        [Fact]
        public async Task Get_ByCategoryIds_ReturnsOnlyThoseCategories()
        {
            IEnumerable<Product> result = await repository.Get(null, null, null, null, [SwimCategoryId]);

            Assert.Equal(new[] { SwimsuitId }, ProductIds(result));
        }

        [Fact]
        public async Task Get_Products_IncludeCategory()
        {
            IEnumerable<Product> result = await repository.Get(null, null, null, null, []);

            Assert.All(result, product => Assert.NotNull(product.Category));
            Assert.Equal("swim", result.Single(product => product.Id == SwimsuitId).Category.CategoryName);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_ProductExists_ReturnsProduct()
        {
            Product result = await repository.GetById(ShirtId);

            Assert.Equal("sport shirt", result.ProductName);
        }

        [Fact]
        public async Task GetById_ProductNotFound_ReturnsNull()
        {
            Product result = await repository.GetById(MissingProductId);

            Assert.Null(result);
        }

        // ---------- helpers ----------

        private void SeedProducts()
        {
            context.Categories.AddRange(
                new Category { Id = RunCategoryId, CategoryName = "run" },
                new Category { Id = SwimCategoryId, CategoryName = "swim" });
            context.Products.AddRange(
                CreateProduct(ShirtId, "sport shirt", RunCategoryId, 100m, "Tshirt"),
                CreateProduct(ShoesId, "running shoes", RunCategoryId, 250m, "Shoes"),
                CreateProduct(SwimsuitId, "swim suit", SwimCategoryId, 80m, "Swimwear"));
            context.SaveChanges();

            // Forget the seeded entities, so Include is really tested and not filled in from tracked objects.
            context.ChangeTracker.Clear();
        }

        private static Product CreateProduct(int id, string name, int categoryId, decimal price, string description) => new()
        {
            Id = id,
            ProductName = name,
            CategoryId = categoryId,
            Price = price,
            Description = description
        };

        private static IEnumerable<int> ProductIds(IEnumerable<Product> products) => products.Select(product => product.Id);

        public void Dispose() => context.Dispose();
    }
}
