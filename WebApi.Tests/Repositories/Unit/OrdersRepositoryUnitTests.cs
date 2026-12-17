using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.Repositories.Unit
{
    public class OrdersRepositoryUnitTests
    {
        private const int ExistingOrderId = 1;
        private const int NonExistingOrderId = 99;
        private const int UserId = 1;
        private const int ChairId = 1;
        private const int ChairQuantity = 2;

        private static Order CreateOrder(int id) => new()
        {
            Id = id,
            Date = new DateOnly(2026, 1, 1),
            OrderSum = 200,
            UserId = UserId,
            OrderItems =
            {
                new OrderItem
                {
                    ProductId = ChairId,
                    Quantity = ChairQuantity,
                    Product = new Product { Id = ChairId, ProductName = "Chair", Price = 100 }
                }
            }
        };

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsOrder()
        {
            // Arrange
            var order = CreateOrder(ExistingOrderId);

            var mockContext = new Mock<storeDBContext>();
            var orders = new List<Order>() { order };
            mockContext.Setup(x => x.Orders).ReturnsDbSet(orders);

            var ordersRepository = new OrdersRepository(mockContext.Object);

            // Act
            var result = await ordersRepository.GetById(ExistingOrderId);

            // Assert
            Assert.Equal(order, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Arrange
            var mockContext = new Mock<storeDBContext>();
            var orders = new List<Order>() { CreateOrder(ExistingOrderId) };
            mockContext.Setup(x => x.Orders).ReturnsDbSet(orders);

            var ordersRepository = new OrdersRepository(mockContext.Object);

            // Act
            var result = await ordersRepository.GetById(NonExistingOrderId);

            // Assert
            Assert.Null(result);
        }

        // Post

        [Fact]
        public async Task Post_ValidOrder_AddsOrderAndSavesChanges()
        {
            // Arrange: Post reads the saved order back after saving, so the mocked set already holds it
            var order = CreateOrder(0);

            var mockContext = new Mock<storeDBContext>();
            var orders = new List<Order>() { order };
            mockContext.Setup(x => x.Orders).ReturnsDbSet(orders);

            var ordersRepository = new OrdersRepository(mockContext.Object);

            // Act
            var result = await ordersRepository.Post(order);

            // Assert
            Assert.Equal(order, result);
            Mock.Get(mockContext.Object.Orders).Verify(set => set.AddAsync(order, It.IsAny<CancellationToken>()), Times.Once);
            mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Post_SaveChangesFails_ThrowsDbUpdateException()
        {
            // Arrange
            var order = CreateOrder(0);

            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(x => x.Orders).ReturnsDbSet(new List<Order>());
            mockContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException());

            var ordersRepository = new OrdersRepository(mockContext.Object);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => ordersRepository.Post(order));
        }
    }
}
