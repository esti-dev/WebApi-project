using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(DatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class OrdersRepositoryIntegrationTests : DatabaseTestBase
    {
        private const int NonExistingId = 999999;
        private const int NewChairQuantity = 1;
        private const int NewPlateQuantity = 4;

        private readonly storeDBContext _dbContext;
        private readonly OrdersRepository _ordersRepository;
        private readonly DatabaseFixture _databaseFixture;

        public OrdersRepositoryIntegrationTests(DatabaseFixture databaseFixture) : base(databaseFixture)
        {
            _databaseFixture = databaseFixture;
            _dbContext = databaseFixture.Context;
            _ordersRepository = new OrdersRepository(_dbContext);
        }

        // A new order of the seeded user: 1 Chair and 4 Plates
        private Order CreateOrder(int userId, int chairProductId) => new()
        {
            Date = new DateOnly(2026, 2, 1),
            OrderSum = NewChairQuantity * _databaseFixture.Chair.Price + NewPlateQuantity * _databaseFixture.Plate.Price,
            UserId = userId,
            OrderItems =
            {
                new OrderItem { ProductId = chairProductId, Quantity = NewChairQuantity },
                new OrderItem { ProductId = _databaseFixture.Plate.Id, Quantity = NewPlateQuantity }
            }
        };

        // GetById

        [Fact]
        public async Task GetById_SeededOrder_ReturnsOrderWithItemsAndProducts()
        {
            // Arrange
            var orderId = _databaseFixture.SeededOrder.Id;

            // Act
            var result = await _ordersRepository.GetById(orderId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(_databaseFixture.SeededUser.Id, result.UserId);
            Assert.Equal(2, result.OrderItems.Count);
            Assert.All(result.OrderItems, orderItem => Assert.NotNull(orderItem.Product));
            Assert.Equal(
                [_databaseFixture.Chair.ProductName, _databaseFixture.Cup.ProductName],
                result.OrderItems.Select(orderItem => orderItem.Product.ProductName).Order());
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Arrange
            var orderId = NonExistingId;

            // Act
            var result = await _ordersRepository.GetById(orderId);

            // Assert
            Assert.Null(result);
        }

        // Post: saving

        [Fact]
        public async Task Post_ValidOrder_SavesOrderWithItems()
        {
            // Arrange
            var order = CreateOrder(_databaseFixture.SeededUser.Id, _databaseFixture.Chair.Id);

            // Act
            var result = await _ordersRepository.Post(order);
            _dbContext.ChangeTracker.Clear();

            // Assert
            Assert.NotEqual(0, result.Id);
            var savedOrder = await _dbContext.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == result.Id);
            Assert.NotNull(savedOrder);
            Assert.Equal(2, savedOrder.OrderItems.Count);
        }

        [Fact]
        public async Task Post_NonExistingUser_ThrowsDbUpdateException()
        {
            // Arrange
            var order = CreateOrder(NonExistingId, _databaseFixture.Chair.Id);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _ordersRepository.Post(order));
        }

        // Post: products of the items

        [Fact]
        public async Task Post_ValidOrder_LoadsProductOfEachItem()
        {
            // Arrange
            var order = CreateOrder(_databaseFixture.SeededUser.Id, _databaseFixture.Chair.Id);

            // Act
            var result = await _ordersRepository.Post(order);

            // Assert
            Assert.All(result.OrderItems, orderItem => Assert.NotNull(orderItem.Product));
            Assert.Equal(
                [_databaseFixture.Chair.ProductName, _databaseFixture.Plate.ProductName],
                result.OrderItems.Select(orderItem => orderItem.Product.ProductName).Order());
        }

        [Fact]
        public async Task Post_NonExistingProduct_ThrowsDbUpdateException()
        {
            // Arrange
            var order = CreateOrder(_databaseFixture.SeededUser.Id, NonExistingId);

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _ordersRepository.Post(order));
        }
    }
}
