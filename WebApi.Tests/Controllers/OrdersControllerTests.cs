using System.Collections.ObjectModel;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Services;
using WebApi.Controllers;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Controllers
{
    public class OrdersControllerTests
    {
        private const int ExistingOrderId = 1;
        private const int NonExistingOrderId = 99;
        private const int UserId = 1;
        private const int ChairId = 1;
        private const int CupId = 3;
        private const int ChairQuantity = 2;
        private const int CupQuantity = 3;
        private const decimal ChairPrice = 100;
        private const decimal CupPrice = 20;
        private const decimal OrderSum = ChairQuantity * ChairPrice + CupQuantity * CupPrice;
        private static readonly DateOnly OrderDate = new(2026, 1, 1);

        private readonly Mock<IOrdersService> mockOrdersService = new();
        private readonly OrdersController ordersController;

        public OrdersControllerTests()
        {
            ordersController = new OrdersController(mockOrdersService.Object, MapperFactory.Create());
        }

        // An order of 2 Chairs and 3 Cups, with the products loaded, as the repository returns it
        private static Order CreateOrder(int id) => new()
        {
            Id = id,
            Date = OrderDate,
            OrderSum = OrderSum,
            UserId = UserId,
            OrderItems =
            {
                new OrderItem { ProductId = ChairId, Quantity = ChairQuantity, Product = new Product { Id = ChairId, ProductName = "Chair", Price = ChairPrice } },
                new OrderItem { ProductId = CupId, Quantity = CupQuantity, Product = new Product { Id = CupId, ProductName = "Cup", Price = CupPrice } }
            }
        };

        private static FromOrderDTO CreateFromOrderDto() => new(
            OrderDate,
            OrderSum,
            UserId,
            new Collection<FromOrderItemDTO> { new(ChairId, ChairQuantity), new(CupId, CupQuantity) });

        private static void AssertIsExpectedOrderDto(ToOrderDTO? orderDto)
        {
            Assert.NotNull(orderDto);
            Assert.Equal(ExistingOrderId, orderDto.Id);
            Assert.Equal(OrderDate, orderDto.Date);
            Assert.Equal(OrderSum, orderDto.OrderSum);
            Assert.Equal(UserId, orderDto.UserId);
            Assert.Equal(
                [new ToOrderItemDTO("Chair", ChairQuantity, ChairPrice), new ToOrderItemDTO("Cup", CupQuantity, CupPrice)],
                orderDto.OrderItems);
        }

        // Get

        [Fact]
        public async Task Get_ExistingId_ReturnsOrderDto()
        {
            // Arrange
            mockOrdersService.Setup(x => x.GetById(ExistingOrderId)).ReturnsAsync(CreateOrder(ExistingOrderId));

            // Act
            var result = await ordersController.Get(ExistingOrderId);

            // Assert
            AssertIsExpectedOrderDto(result.Value);
        }

        [Fact]
        public async Task Get_NonExistingId_ReturnsNoContent()
        {
            // Arrange
            mockOrdersService.Setup(x => x.GetById(NonExistingOrderId)).ReturnsAsync((Order)null!);

            // Act
            var result = await ordersController.Get(NonExistingOrderId);

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }

        // Post

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedAtActionWithOrderDto()
        {
            // Arrange: the service gets the order mapped from the DTO
            mockOrdersService
                .Setup(x => x.Post(It.Is<Order>(order =>
                    order.UserId == UserId
                    && order.OrderSum == OrderSum
                    && order.OrderItems.Count == 2
                    && order.OrderItems.Any(item => item.ProductId == ChairId && item.Quantity == ChairQuantity)
                    && order.OrderItems.Any(item => item.ProductId == CupId && item.Quantity == CupQuantity))))
                .ReturnsAsync(CreateOrder(ExistingOrderId));

            // Act
            var result = await ordersController.Post(CreateFromOrderDto());

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.Get), createdResult.ActionName);
            Assert.Equal(ExistingOrderId, createdResult.RouteValues!["Id"]);
            AssertIsExpectedOrderDto(createdResult.Value as ToOrderDTO);
        }

        [Fact]
        public async Task Post_ServiceFails_ExceptionIsNotCaught()
        {
            // Arrange
            mockOrdersService.Setup(x => x.Post(It.IsAny<Order>())).ThrowsAsync(new DbUpdateException());

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => ordersController.Post(CreateFromOrderDto()));
        }

        // Post: the order sum must match the product prices

        [Fact]
        public async Task Post_SumDoesNotMatch_ReturnsBadRequest()
        {
            // Arrange
            var orderSumMismatchException = new OrderSumMismatchException();
            mockOrdersService.Setup(x => x.Post(It.IsAny<Order>())).ThrowsAsync(orderSumMismatchException);

            // Act
            var result = await ordersController.Post(CreateFromOrderDto());

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(orderSumMismatchException.Message, badRequestResult.Value);
        }
    }
}
