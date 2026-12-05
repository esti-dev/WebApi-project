using DTOs;
using Entities;
using AutoMapper;
namespace WebApi
{
    public class AutoMapping:Profile
    {
        public AutoMapping()
        {
            // DTOs are records: their compiler-generated copy constructor must not be picked by AutoMapper.
            ShouldUseConstructor = constructor => constructor.IsPublic;

            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Product, ProductDTO>().ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName)).ReverseMap();
            CreateMap<OrderItem, ToOrderItemDTO>()
                .ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName))
                .ForCtorParam("Price", opt => opt.MapFrom(src => src.Product.Price))
                .ReverseMap();
            CreateMap<FromOrderItemDTO, OrderItem>().ReverseMap();
            CreateMap<User, ToUserDTO>().ReverseMap();
            CreateMap<FromUserDTO, User>().ReverseMap();
            CreateMap<Order, ToOrderDTO>().ReverseMap();
            CreateMap<FromOrderDTO, Order>().ReverseMap();
            CreateMap<LoginUserDTO, LoginUser>().ReverseMap();
        }
    }
}
