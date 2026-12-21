using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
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

        private const decimal ChairPrice = 100;
        private const int ChairQuantity = 2;
        private const decimal CorrectOrderSum = ChairQuantity * ChairPrice;
        private const decimal WrongOrderSum = 1;

        private static Order CreateOrder(int id, decimal orderSum = CorrectOrderSum) => new()
        {
            Id = id,
            Date = new DateOnly(2026, 1, 1),
            OrderSum = orderSum,
            UserId = UserId,
            OrderItems = { new OrderItem { ProductId = ChairId, Quantity = ChairQuantity } }
        };

        // The service checks the order sum against the product prices, so the products repository returns the chair's price.
        private static OrdersService CreateOrdersService(IOrdersRepository ordersRepository)
        {
            var mockProductsRepository = new Mock<IProductsRepository>();
            mockProductsRepository
                .Setup(x => x.GetById(ChairId))
                .ReturnsAsync(new Product { Id = ChairId, ProductName = "Chair", Price = ChairPrice });

            return new OrdersService(ordersRepository, mockProductsRepository.Object, NullLogger<OrdersService>.Instance);
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsOrder()
        {
            // Arrange
            var order = CreateOrder(ExistingOrderId);

            var mockOrdersRepository = new Mock<IOrdersRepository>();
            mockOrdersRepository.Setup(x => x.GetById(ExistingOrderId)).ReturnsAsync(order);

            var ordersService = CreateOrdersService(mockOrdersRepository.Object);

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

            var ordersService = CreateOrdersService(mockOrdersRepository.Object);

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

            var ordersService = CreateOrdersService(mockOrdersRepository.Object);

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

            var ordersService = CreateOrdersService(mockOrdersRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => ordersService.Post(order));
        }

        // Post: the order sum must match the product prices

        [Fact]
        public async Task Post_SumMatchesProductPrices_SavesOrder()
        {
            // Arrange: 2 chairs at 100 each, and the client sends 200
            var order = CreateOrder(0, CorrectOrderSum);

            var mockOrdersRepository = new Mock<IOrdersRepository>();
            mockOrdersRepository.Setup(x => x.Post(order)).ReturnsAsync(CreateOrder(ExistingOrderId));

            var ordersService = CreateOrdersService(mockOrdersRepository.Object);

            // Act
            await ordersService.Post(order);

            // Assert
            mockOrdersRepository.Verify(x => x.Post(order), Times.Once);
        }

        [Fact]
        public async Task Post_SumDoesNotMatch_ThrowsOrderSumMismatchExceptionAndDoesNotSave()
        {
            // Arrange: 2 chairs at 100 each, but the client sends 1
            var order = CreateOrder(0, WrongOrderSum);

            var mockOrdersRepository = new Mock<IOrdersRepository>();
            var ordersService = CreateOrdersService(mockOrdersRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<OrderSumMismatchException>(() => ordersService.Post(order));
            mockOrdersRepository.Verify(x => x.Post(It.IsAny<Order>()), Times.Never);
        }
    }
}
