using Ardalis.Result;
using Kume.Administracion.Domain.Dto;

namespace Kume.Administracion.Domain.Interface;

public interface IOrganizationService
{
    Task<Result<OrganizationDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<OrganizationDto>> CreateAsync(CreateOrganizationDto dto, CancellationToken cancellationToken = default);
    Task<Result<OrganizationDto>> UpdateAsync(int id, UpdateOrganizationDto dto, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
