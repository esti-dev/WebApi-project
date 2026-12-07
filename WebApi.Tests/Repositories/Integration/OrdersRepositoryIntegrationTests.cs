using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(StoreTestDatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class OrdersRepositoryIntegrationTests : DatabaseTestBase
    {
        private const int MissingProductId = 999999;

        private readonly OrdersRepository repository;
        private readonly User user = new() { Email = "order@example.com", FirstName = "Order", LastName = "User", Password = "pass" };
        private readonly Product shirt;
        private readonly Product swimsuit;

        public OrdersRepositoryIntegrationTests(StoreTestDatabase database) : base(database)
        {
            repository = new OrdersRepository(Context);
            var category = new Category { CategoryName = "sport" };
            shirt = new Product { ProductName = "sport shirt", Price = 100m, Category = category };
            swimsuit = new Product { ProductName = "swim suit", Price = 80m, Category = category };
        }

        // ---------- Post ----------

        [Fact]
        public async Task Post_ValidOrder_SavesOrderAndItemsWithNewIds()
        {
            await SaveAsync(user, shirt);
            ClearTracking();

            Order result = await repository.Post(CreateOrder((shirt.Id, 2)));
            ClearTracking();

            Order savedOrder = await Context.Orders.Include(order => order.OrderItems).SingleAsync(order => order.Id == result.Id);
            OrderItem savedItem = Assert.Single(savedOrder.OrderItems);
            Assert.True(savedItem.Id > 0);
            Assert.Equal(shirt.Id, savedItem.ProductId);
            Assert.Equal(2, savedItem.Quantity);
        }

        [Fact]
        public async Task Post_OrderWithTwoProducts_ReturnsNameAndPriceForEachItem()
        {
            await SaveAsync(user, shirt, swimsuit);
            ClearTracking();

            Order result = await repository.Post(CreateOrder((shirt.Id, 2), (swimsuit.Id, 1)));

            Assert.Equal(
                new[] { ("sport shirt", 100m), ("swim suit", 80m) },
                result.OrderItems.Select(item => (item.Product.ProductName, item.Product.Price)).Order());
        }

        [Fact]
        public async Task Post_ProductDoesNotExist_ThrowsDbUpdateException()
        {
            await SaveAsync(user);
            ClearTracking();

            await Assert.ThrowsAsync<DbUpdateException>(() => repository.Post(CreateOrder((MissingProductId, 1))));
        }

        // ---------- helpers ----------

        private Order CreateOrder(params (int ProductId, int Quantity)[] items) => new()
        {
            Date = new DateOnly(2026, 12, 5),
            OrderSum = 200m,
            UserId = user.Id,
            OrderItems = items
                .Select(item => new OrderItem { ProductId = item.ProductId, Quantity = item.Quantity })
                .ToList()
        };
    }
}
