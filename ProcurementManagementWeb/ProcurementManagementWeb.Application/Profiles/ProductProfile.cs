using AutoMapper;
using ProcurementManagementWeb.Application.Dto.Input.Product;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Application.Profiles;

/// <summary>
/// Класс конфигурации маппера для профиля товаров.
/// </summary>
public class ProductProfile : Profile
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public ProductProfile()
    {
        CreateMap<ProductEntity, ProductOutput>()
            .ForMember(dest =>
                dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest =>
                dest.Code,
                opt => opt.MapFrom(src => src.Code))
             .ForMember(dest =>
                dest.Name,
                opt => opt.MapFrom(src => src.Name.Trim()))
             .ForMember(dest =>
                dest.Price,
                opt => opt.MapFrom(src => src.Price))
             .ForMember(dest =>
                dest.ImageUrl,
                opt => opt.MapFrom(src => src.ImageUrl));

        CreateMap<CreateProductInput, ProductEntity>()
           .ForMember(dest =>
               dest.Code,
               opt => opt.MapFrom(src => src.Code.Trim().ToUpperInvariant()))
            .ForMember(dest =>
               dest.Name,
               opt => opt.MapFrom(src => src.Name.Trim()))
            .ForMember(dest =>
               dest.Price,
               opt => opt.MapFrom(src => src.Price))
            .ForMember(dest =>
               dest.ImageUrl,
               opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.ImageUrl)
               ? null
               : src.ImageUrl));

        CreateMap<UpdateProductInput, ProductEntity>()
           .ForMember(dest =>
               dest.Id,
               opt => opt.MapFrom(src => src.ProductId))           
            .ForMember(dest =>
               dest.Name,
               opt => opt.MapFrom(src => src.Name.Trim()))
            .ForMember(dest =>
               dest.Price,
               opt => opt.MapFrom(src => src.Price))
           .ForMember(dest =>
               dest.ImageUrl,
               opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.ImageUrl)
               ? null
               : src.ImageUrl));
    }
}