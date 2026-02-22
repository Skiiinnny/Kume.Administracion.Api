namespace Kume.Administracion.Domain.Dto;

public record OrganizationDto(
    int Id,
    string Name,
    string Address,
    string Rut,
    string LegalContact,
    DateTime? CreatedAt
);
