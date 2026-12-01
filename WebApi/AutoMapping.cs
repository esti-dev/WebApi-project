using DTOs;
using Entities;
using AutoMapper;
namespace WebApi
{
    public class AutoMapping:Profile
    {
        public AutoMapping() 
        {
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Product, ProductDTO>().ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName)).ReverseMap();
            CreateMap<OrderItem, ToOrderItemDTO>().ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName)).ReverseMap();
            CreateMap<FromOrderItemDTO, OrderItem>().ReverseMap();
            CreateMap<User, ToUserDTO>().ReverseMap();
            CreateMap<FromUserDTO, User>().ReverseMap();
            CreateMap<Order, ToOrderDTO>().ReverseMap();
            CreateMap<FromOrderDTO, Order>().ReverseMap();
        }
    }
}
