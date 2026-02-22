using AutoMapper;
using Kume.Administracion.Domain.Dto;
using Kume.Administracion.Domain.Models;

namespace Kume.Administracion.Application.Mapper;

public class OrganizationMapper : Profile
{
    public OrganizationMapper()
    {
        CreateMap<CreateOrganizationDto, Organization>()
            .ForMember(dest => dest.name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.address, opt => opt.MapFrom(src => src.Address))
            .ForMember(dest => dest.rut, opt => opt.MapFrom(src => src.Rut))
            .ForMember(dest => dest.legal_contact, opt => opt.MapFrom(src => src.LegalContact))
            .ForMember(dest => dest.id, opt => opt.Ignore())
            .ForMember(dest => dest.created_at, opt => opt.Ignore())
            .ForMember(dest => dest.periods, opt => opt.Ignore())
            .ForMember(dest => dest.units, opt => opt.Ignore());

        CreateMap<UpdateOrganizationDto, Organization>()
            .ForMember(dest => dest.name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.address, opt => opt.MapFrom(src => src.Address))
            .ForMember(dest => dest.rut, opt => opt.MapFrom(src => src.Rut))
            .ForMember(dest => dest.legal_contact, opt => opt.MapFrom(src => src.LegalContact))
            .ForMember(dest => dest.id, opt => opt.Ignore())
            .ForMember(dest => dest.created_at, opt => opt.Ignore())
            .ForMember(dest => dest.periods, opt => opt.Ignore())
            .ForMember(dest => dest.units, opt => opt.Ignore());

        CreateMap<Organization, OrganizationDto>()
            .ConstructUsing(src => new OrganizationDto(
                src.id,
                src.name ?? string.Empty,
                src.address ?? string.Empty,
                src.rut ?? string.Empty,
                src.legal_contact ?? string.Empty,
                src.created_at
            ));
    }
}
