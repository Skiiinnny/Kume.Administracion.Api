namespace Kume.Administracion.Domain.Dto;

public record CreateOrganizationDto(
    string Name,
    string Address,
    string Rut,
    string LegalContact
);
