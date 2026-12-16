using AutoMapper;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Application.Profiles;

/// <summary>
/// Класс конфигурации маппера для профиля заявок.
/// </summary>
public class PurchaseRequestProfile : Profile
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public PurchaseRequestProfile()
    {
        CreateMap<PurchaseRequestItemEntity, PurchaseRequestItemOutput>()
            .ForMember(dest => dest.ProductCode,
                opt => opt.MapFrom(src => src.ProductEntity != null
                ? src.ProductEntity.Code
                : string.Empty))

            .ForMember(dest => dest.ProductName,
                opt => opt.MapFrom(src => src.ProductEntity != null
                ? src.ProductEntity.Name
                : string.Empty))

            .ForMember(dest => dest.TotalPrice,
                opt => opt.MapFrom(src => src.Quantity * src.ProductUnitPrice));

        CreateMap<PurchaseRequestEntity, PurchaseRequestOutput>()
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status.ToString()))

              .ForMember(dest => dest.CreatorFullName,
                opt => opt.MapFrom(src => src.CreatorFullName))

            .ForMember(dest => dest.CreatorFullName,
                opt => opt.MapFrom(src => src.CreatorFullName))

            .ForMember(dest => dest.DecidedFullName,
                opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.DecidedFullName)
                ?
                " "
                : src.DecidedFullName))

            .ForMember(dest => dest.DepartmentName,
                opt => opt.MapFrom(src => src.DepartmentEntity != null
                ? src.DepartmentEntity.Name
                : null))

            .ForMember(dest => dest.Items,
                opt => opt.MapFrom(src => src.PurchaseRequestItemEntities))

            .ForMember(dest => dest.TotalAmount,
                opt => opt.MapFrom(src => src.PurchaseRequestItemEntities
                    .Sum(i => i.Quantity * i.ProductUnitPrice)));
    }
}
