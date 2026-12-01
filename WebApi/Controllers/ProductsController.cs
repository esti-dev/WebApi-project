using Microsoft.AspNetCore.Mvc;
using Entities;
using Services;
using AutoMapper;
using DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // GET: api/<ProductsController>

        IProductsService productService;
        IMapper mapper;

        public ProductsController(IProductsService productService, IMapper mapper)
        {
            this.mapper = mapper;
            this.productService = productService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> Get(string? name, int? maxPrice, int? minPrice, string? desc, [FromQuery] int?[] categoryIds)
        {
            IEnumerable<Product> p = await productService.Get(name, maxPrice, minPrice, desc, categoryIds);
            return p == null? NoContent(): Ok(mapper.Map<IEnumerable<ProductDTO>>(p));
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> Get(int id)
        {
            Product product = await productService.GetById(id);
            if (product != null)
            {
                return mapper.Map<ProductDTO>(product);
            }
            return NoContent();
        }
    }
}
