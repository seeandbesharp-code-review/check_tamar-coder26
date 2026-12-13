using DTOs;
using AutoMapper;
using Entities;

namespace MyProject
{
    public class Mapping:Profile
    {
        public Mapping()
        {
            CreateMap<Users, UserResponseDTO>().ReverseMap();
            CreateMap<Users, UserRequestDTO>().ReverseMap();
            CreateMap<Product, ProductResponseDTO>().ReverseMap();
            CreateMap<Product, ProductResponseDTO>().ReverseMap();
            CreateMap<Order, OrderResponseDTO>().ReverseMap();
            CreateMap<Order, OrderRequestDTO>().ReverseMap();
            CreateMap<Category,CategoryDTO>().ReverseMap();
           
        }

    }
}
