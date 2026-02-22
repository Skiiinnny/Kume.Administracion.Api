using Kume.Administracion.Domain.Models;

namespace Kume.Administracion.Domain.Interface;

public interface IOrganizationRepository
{
    Task<Organization?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Organization> AddAsync(Organization entity, CancellationToken cancellationToken = default);
    Task<Organization> UpdateAsync(Organization entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
