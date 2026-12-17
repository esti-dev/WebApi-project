using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class OrdersServiceTests
    {
        private const int ExistingOrderId = 1;
        private const int NonExistingOrderId = 99;
        private const int UserId = 1;
        private const int ChairId = 1;

        private static Order CreateOrder(int id) => new()
        {
            Id = id,
            Date = new DateOnly(2026, 1, 1),
            OrderSum = 200,
            UserId = UserId,
            OrderItems = { new OrderItem { ProductId = ChairId, Quantity = 2 } }
        };

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsOrder()
        {
            // Arrange
            var order = CreateOrder(ExistingOrderId);

            var mockOrdersRepository = new Mock<IOrdersRepository>();
            mockOrdersRepository.Setup(x => x.GetById(ExistingOrderId)).ReturnsAsync(order);

            var ordersService = new OrdersService(mockOrdersRepository.Object);

            // Act
            var result = await ordersService.GetById(ExistingOrderId);

            // Assert
            Assert.Equal(order, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Arrange
            var mockOrdersRepository = new Mock<IOrdersRepository>();
            mockOrdersRepository.Setup(x => x.GetById(NonExistingOrderId)).ReturnsAsync((Order)null!);

            var ordersService = new OrdersService(mockOrdersRepository.Object);

            // Act
            var result = await ordersService.GetById(NonExistingOrderId);

            // Assert
            Assert.Null(result);
        }

        // Post

        [Fact]
        public async Task Post_ValidOrder_ReturnsSavedOrder()
        {
            // Arrange
            var order = CreateOrder(0);
            var savedOrder = CreateOrder(ExistingOrderId);

            var mockOrdersRepository = new Mock<IOrdersRepository>();
            mockOrdersRepository.Setup(x => x.Post(order)).ReturnsAsync(savedOrder);

            var ordersService = new OrdersService(mockOrdersRepository.Object);

            // Act
            var result = await ordersService.Post(order);

            // Assert
            Assert.Equal(savedOrder, result);
            mockOrdersRepository.Verify(x => x.Post(order), Times.Once);
        }

        [Fact]
        public async Task Post_RepositoryFails_ThrowsException()
        {
            // Arrange
            var order = CreateOrder(0);

            var mockOrdersRepository = new Mock<IOrdersRepository>();
            mockOrdersRepository.Setup(x => x.Post(order)).ThrowsAsync(new DbUpdateException());

            var ordersService = new OrdersService(mockOrdersRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => ordersService.Post(order));
        }
    }
}
