namespace Kume.Administracion.Domain.Dto;

public record UpdateOrganizationDto(
    string Name,
    string Address,
    string Rut,
    string LegalContact
);
