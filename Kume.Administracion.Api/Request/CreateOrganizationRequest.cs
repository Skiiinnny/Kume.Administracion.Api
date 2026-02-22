namespace Kume.Administracion.Api.Request;

public record CreateOrganizationRequest(
    string Name,
    string Address,
    string Rut,
    string LegalContact
);
