using AutoMapper;
using ProcurementManagementWeb.Application.Dto.Input.Department;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Application.Profiles;

/// <summary>
/// Класс конфигурации маппера для профиля отдела.
/// </summary>
public class DepartmentProfile : Profile
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public DepartmentProfile()
    {
        CreateMap<DepartmentEntity, DepartmentOutput>()
            .ForMember(dest =>
                dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest =>
                dest.Code,
                opt => opt.MapFrom(src => src.Code))
             .ForMember(dest =>
                dest.Name,
                opt => opt.MapFrom(src => src.Name));

        CreateMap<CreateDepartmentInput, DepartmentEntity>()
           .ForMember(dest =>
               dest.Code,
               opt => opt.MapFrom(src => src.Code.Trim().ToUpperInvariant()))
            .ForMember(dest =>
               dest.Name,
               opt => opt.MapFrom(src => src.Name.Trim()));

        CreateMap<UpdateDepartmentInput, DepartmentEntity>()
          .ForMember(dest =>
              dest.Id,
              opt => opt.MapFrom(src => src.DepartmentId))
           .ForMember(dest =>
              dest.Name,
              opt => opt.MapFrom(src => src.Name.Trim()));
    }
}