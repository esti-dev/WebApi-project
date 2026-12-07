using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class OrdersServiceTests
    {
        private const int ExistingOrderId = 1;
        private const int MissingOrderId = 99;

        private readonly Mock<IOrdersRepository> ordersRepositoryMock = new();
        private readonly OrdersService service;

        public OrdersServiceTests()
        {
            service = new OrdersService(ordersRepositoryMock.Object);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_OrderExists_ReturnsOrder()
        {
            Order order = CreateOrder(ExistingOrderId);
            ordersRepositoryMock.Setup(repository => repository.GetById(ExistingOrderId)).ReturnsAsync(order);

            Order result = await service.GetById(ExistingOrderId);

            Assert.Same(order, result);
        }

        [Fact]
        public async Task GetById_OrderNotFound_ReturnsNull()
        {
            ordersRepositoryMock.Setup(repository => repository.GetById(MissingOrderId)).ReturnsAsync((Order)null!);

            Order result = await service.GetById(MissingOrderId);

            Assert.Null(result);
        }

        // ---------- Post ----------

        [Fact]
        public async Task Post_ValidOrder_SavesAndReturnsOrder()
        {
            Order newOrder = CreateOrder(0);
            Order savedOrder = CreateOrder(ExistingOrderId);
            ordersRepositoryMock.Setup(repository => repository.Post(newOrder)).ReturnsAsync(savedOrder);

            Order result = await service.Post(newOrder);

            Assert.Same(savedOrder, result);
            ordersRepositoryMock.Verify(repository => repository.Post(newOrder), Times.Once);
        }

        // ---------- helpers ----------

        private static Order CreateOrder(int id) => new()
        {
            Id = id,
            Date = new DateOnly(2026, 12, 5),
            OrderSum = 200m,
            UserId = 1,
            OrderItems = new List<OrderItem> { new() { ProductId = 1, Quantity = 2 } }
        };
    }
}
