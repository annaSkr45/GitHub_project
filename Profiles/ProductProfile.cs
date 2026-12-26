/*using AutoMapper;
using ProductManagement.API.DTOs;
using ProductManagement.API.Models;

namespace ProductManagement.API.Profiles;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductReadDto>();
        CreateMap<ProductCreateDto, Product>()
            .ForMember(d => d.Id, o => o.Ignore());
        
    }
}*/

using AutoMapper;
using ProductManagement.API.DTOs;
using ProductManagement.API.Models;

namespace ProductManagement.API.Profiles;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductReadDto>()
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s =>
                s.ImageFileName == null
                    ? null
                    : "/api/products/" + s.Id + "/image"));

        CreateMap<ProductCreateDto, Product>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.ImageFileName, o => o.Ignore());
    }
}