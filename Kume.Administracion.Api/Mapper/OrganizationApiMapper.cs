using AutoMapper;
using Kume.Administracion.Api.Request;
using Kume.Administracion.Api.Response;
using Kume.Administracion.Domain.Dto;

namespace Kume.Administracion.Api.Mapper;

public class OrganizationApiMapper : Profile
{
    public OrganizationApiMapper()
    {
        CreateMap<CreateOrganizationRequest, CreateOrganizationDto>()
            .ConstructUsing(src => new CreateOrganizationDto(
                src.Name,
                src.Address,
                src.Rut,
                src.LegalContact
            ));

        CreateMap<UpdateOrganizationRequest, UpdateOrganizationDto>()
            .ConstructUsing(src => new UpdateOrganizationDto(
                src.Name,
                src.Address,
                src.Rut,
                src.LegalContact
            ));

        CreateMap<OrganizationDto, OrganizationResponse>()
            .ConstructUsing(src => new OrganizationResponse(
                src.Id,
                src.Name,
                src.Address,
                src.Rut,
                src.LegalContact,
                src.CreatedAt
            ));
    }
}
