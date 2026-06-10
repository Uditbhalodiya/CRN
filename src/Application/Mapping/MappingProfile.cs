using AutoMapper;
using Domain.Entities;
using Application.DTOs;

namespace Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

        CreateMap<Item, ItemDto>();

        CreateMap<CreateProductDto, Product>()
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

        CreateMap<CreateItemDto, Item>();

        CreateMap<UpdateProductDto, Product>()
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

        CreateMap<UpdateItemDto, Item>();
    }
}
