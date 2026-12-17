using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class OrdersRepository : IOrdersRepository
    {
        storeDBContext context;
        public OrdersRepository(storeDBContext context)
        {
            this.context = context;
        }
        public async Task<Order> GetById(int id)
        {
            return await context.Orders
                .Include(order => order.OrderItems)
                .ThenInclude(orderItem => orderItem.Product)
                .FirstOrDefaultAsync(order => order.Id == id);
        }
        public async Task<Order> Post(Order order)
        {
            await context.Orders.AddAsync(order);
            await context.SaveChangesAsync();
            await context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).FirstAsync(o => o.Id == order.Id);
            return order;
        }
    }
}
