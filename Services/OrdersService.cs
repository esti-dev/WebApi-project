using System;
using System.Collections.Generic;
using System.Text;
using Entities;
using Microsoft.Extensions.Logging;
using Repository;

namespace Services
{
    public class OrdersService : IOrdersService
    {
        IOrdersRepository orderRepository;
        IProductsRepository productsRepository;
        ILogger<OrdersService> logger;
        public OrdersService(IOrdersRepository orderRepository, IProductsRepository productsRepository, ILogger<OrdersService> logger)
        {
            this.logger = logger;
            this.productsRepository = productsRepository;
            this.orderRepository = orderRepository;
        }

        public async Task<Order> GetById(int id)
        {
            return await orderRepository.GetById(id);
        }

        public async Task<Order> Post(Order order)
        {
            if (!await IsOrderSumValid(order))
            {
                logger.LogWarning("The order total received by the client does not match the amount calculated on the server.");
                throw new OrderSumMismatchException();
            }

            return await orderRepository.Post(order);
        }

        // The client's OrderSum must equal the sum calculated here from the real product prices.
        private async Task<bool> IsOrderSumValid(Order order)
        {
            decimal orderSum = 0;

            foreach (OrderItem orderItem in order.OrderItems)
            {
                orderSum += orderItem.Quantity * (await productsRepository.GetById(orderItem.ProductId)).Price;
            }

            return order.OrderSum == orderSum;
        }
    }
}
