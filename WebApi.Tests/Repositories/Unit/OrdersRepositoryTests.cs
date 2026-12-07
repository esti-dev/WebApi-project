using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Unit
{
    public class OrdersRepositoryTests : IDisposable
    {
        private const int ShirtId = 1;
        private const int SwimsuitId = 2;
        private const int ExistingOrderId = 1;
        private const int MissingOrderId = 99;
        private const int UserId = 1;

        private readonly storeDBContext context = InMemoryContextFactory.Create();
        private readonly OrdersRepository repository;

        public OrdersRepositoryTests()
        {
            repository = new OrdersRepository(context);
            SeedProducts();
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_OrderExists_ReturnsOrder()
        {
            context.Orders.Add(new Order { Id = ExistingOrderId, Date = new DateOnly(2026, 12, 5), OrderSum = 200m, UserId = UserId });
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            Order result = await repository.GetById(ExistingOrderId);

            Assert.Equal(200m, result.OrderSum);
        }

        [Fact]
        public async Task GetById_OrderNotFound_ReturnsNull()
        {
            Order result = await repository.GetById(MissingOrderId);

            Assert.Null(result);
        }

        // ---------- Post ----------

        [Fact]
        public async Task Post_ValidOrder_SavesOrderWithItems()
        {
            await repository.Post(CreateOrder((ShirtId, 2)));
            context.ChangeTracker.Clear();

            Order savedOrder = await context.Orders.Include(order => order.OrderItems).SingleAsync();
            OrderItem savedItem = Assert.Single(savedOrder.OrderItems);
            Assert.Equal(ShirtId, savedItem.ProductId);
            Assert.Equal(2, savedItem.Quantity);
        }

        [Fact]
        public async Task Post_OrderWithTwoProducts_ReturnsItemsWithProductLoaded()
        {
            Order result = await repository.Post(CreateOrder((ShirtId, 2), (SwimsuitId, 1)));

            Assert.Equal(
                new[] { "sport shirt", "swim suit" },
                result.OrderItems.Select(item => item.Product.ProductName).Order());
        }

        // ---------- helpers ----------

        private void SeedProducts()
        {
            context.Products.AddRange(
                new Product { Id = ShirtId, ProductName = "sport shirt", Price = 100m, CategoryId = 1 },
                new Product { Id = SwimsuitId, ProductName = "swim suit", Price = 80m, CategoryId = 2 });
            context.SaveChanges();
            context.ChangeTracker.Clear();
        }

        private static Order CreateOrder(params (int ProductId, int Quantity)[] items) => new()
        {
            Date = new DateOnly(2026, 12, 5),
            OrderSum = 200m,
            UserId = UserId,
            OrderItems = items
                .Select(item => new OrderItem { ProductId = item.ProductId, Quantity = item.Quantity })
                .ToList()
        };

        public void Dispose() => context.Dispose();
    }
}
