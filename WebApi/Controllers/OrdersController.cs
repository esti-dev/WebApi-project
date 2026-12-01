using AutoMapper;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Services;
using DTOs;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        IOrdersService orderService;
        IProductsService productsService;
        IMapper mapper;

        public OrdersController(IOrdersService orderService, IProductsService productsService, IMapper mapper)
        {
            this.orderService = orderService;
            this.productsService = productsService;
            this.mapper = mapper;
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ToOrderDTO>> Get(int id)
        {
            Order order = await orderService.GetById(id);
            if (order != null)
            {
                return mapper.Map<ToOrderDTO>(order);
            }
            return NoContent();
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<ToOrderDTO>> Post([FromBody] FromOrderDTO orderDto)
        {
            //decimal orderSum = 0;

            //foreach (OrderItem orderItem in order.OrderItems)
            //{
            //    orderSum += orderItem.Quantity * (await productsService.GetById(orderItem.ProductId)).Price;
            //}
            //order.OrderSum = orderSum;
            Order order = await orderService.Post(mapper.Map<Order>(orderDto));
            return CreatedAtAction(nameof(Get), new { Id = order.Id }, mapper.Map<ToOrderDTO>(order));
        }
    }
}
