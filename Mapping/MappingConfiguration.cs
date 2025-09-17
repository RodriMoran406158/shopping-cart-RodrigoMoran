using AutoMapper;
using shopping_cart_RodrigoMoran406158.Domain;
using shopping_cart_RodrigoMoran406158.Dtos;

namespace shopping_cart_RodrigoMoran406158.Mapping
{
    public class MappingConfiguration : Profile
    {
        public MappingConfiguration()
        {
            CreateMap<User, UserDto>();
            CreateMap<ProductDto, Product>();
        }
    }
}
