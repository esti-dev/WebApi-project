using System.Collections.ObjectModel;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;
using WebApi.Tests.TestHelpers;

namespace WebApi.Tests.Controllers
{
    public class OrdersControllerTests
    {
        private const int ExistingOrderId = 1;
        private const int MissingOrderId = 99;
        private const int UserId = 1;
        private const int ProductId = 1;
        private const int Quantity = 2;
        private const string ProductName = "sport shirt";
        private const decimal ProductPrice = 100m;
        private const decimal OrderSum = 200m;
        private static readonly DateOnly OrderDate = new(2026, 12, 5);

        private readonly Mock<IOrdersService> ordersServiceMock = new();
        private readonly Mock<IProductsService> productsServiceMock = new();
        private readonly OrdersController controller;

        public OrdersControllerTests()
        {
            controller = new OrdersController(ordersServiceMock.Object, productsServiceMock.Object, MapperFactory.Create());
        }

        // ---------- GET api/Orders/{id} ----------

        [Fact]
        public async Task Get_OrderExists_ReturnsOrderDto()
        {
            ordersServiceMock.Setup(service => service.GetById(ExistingOrderId)).ReturnsAsync(CreateOrder(ExistingOrderId));

            ActionResult<ToOrderDTO> result = await controller.Get(ExistingOrderId);

            ToOrderDTO orderDto = Assert.IsType<ToOrderDTO>(result.Value);
            Assert.Equal(ExistingOrderId, orderDto.Id);
            Assert.Equal(OrderDate, orderDto.Date);
            Assert.Equal(OrderSum, orderDto.OrderSum);
            Assert.Equal(UserId, orderDto.UserId);
        }

        [Fact]
        public async Task Get_OrderWithItems_MapsProductNameAndPrice()
        {
            ordersServiceMock.Setup(service => service.GetById(ExistingOrderId)).ReturnsAsync(CreateOrder(ExistingOrderId));

            ActionResult<ToOrderDTO> result = await controller.Get(ExistingOrderId);

            ToOrderDTO orderDto = Assert.IsType<ToOrderDTO>(result.Value);
            ToOrderItemDTO item = Assert.Single(orderDto.OrderItems);
            Assert.Equal(new ToOrderItemDTO(ProductName, Quantity, ProductPrice), item);
        }

        [Fact]
        public async Task Get_OrderNotFound_ReturnsNoContent()
        {
            ordersServiceMock.Setup(service => service.GetById(MissingOrderId)).ReturnsAsync((Order)null!);

            ActionResult<ToOrderDTO> result = await controller.Get(MissingOrderId);

            Assert.IsType<NoContentResult>(result.Result);
        }

        // ---------- POST api/Orders ----------

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedAtActionWithOrder()
        {
            ordersServiceMock.Setup(service => service.Post(It.IsAny<Order>())).ReturnsAsync(CreateOrder(ExistingOrderId));

            ActionResult<ToOrderDTO> result = await controller.Post(CreateOrderDto());

            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.Get), created.ActionName);
            Assert.Equal(ExistingOrderId, created.RouteValues!["Id"]);
            Assert.Equal(ExistingOrderId, Assert.IsType<ToOrderDTO>(created.Value).Id);
        }

        [Fact]
        public async Task Post_ValidOrder_PassesMappedOrderWithItemsToService()
        {
            ordersServiceMock.Setup(service => service.Post(It.IsAny<Order>())).ReturnsAsync(CreateOrder(ExistingOrderId));

            await controller.Post(CreateOrderDto());

            ordersServiceMock.Verify(service => service.Post(It.Is<Order>(order =>
                order.UserId == UserId &&
                order.OrderSum == OrderSum &&
                order.Date == OrderDate &&
                order.OrderItems.Count == 1 &&
                order.OrderItems.First().ProductId == ProductId &&
                order.OrderItems.First().Quantity == Quantity)), Times.Once);
        }

        // ---------- helpers ----------

        private static FromOrderDTO CreateOrderDto() =>
            new(OrderDate, OrderSum, UserId, new Collection<FromOrderItemDTO> { new(ProductId, Quantity) });

        private static Order CreateOrder(int id) => new()
        {
            Id = id,
            Date = OrderDate,
            OrderSum = OrderSum,
            UserId = UserId,
            OrderItems = new List<OrderItem>
            {
                new()
                {
                    Id = 1,
                    OrderId = id,
                    ProductId = ProductId,
                    Quantity = Quantity,
                    Product = new Product { Id = ProductId, ProductName = ProductName, Price = ProductPrice }
                }
            }
        };
    }
}
