namespace Kume.Administracion.Api.Request;

public record UpdateOrganizationRequest(
    string Name,
    string Address,
    string Rut,
    string LegalContact
);
