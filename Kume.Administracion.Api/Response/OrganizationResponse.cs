namespace Kume.Administracion.Api.Response;

public record OrganizationResponse(
    int Id,
    string Name,
    string Address,
    string Rut,
    string LegalContact,
    DateTime? CreatedAt
);
