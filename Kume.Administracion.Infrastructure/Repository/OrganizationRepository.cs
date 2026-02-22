using Kume.Administracion.Domain.Interface;
using Kume.Administracion.Domain.Models;
using Kume.Administracion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kume.Administracion.Infrastructure.Repository;

public class OrganizationRepository : IOrganizationRepository
{
    private readonly AdministracionDbContext _dbContext;

    public OrganizationRepository(AdministracionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Organization?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.organizations
            .FirstOrDefaultAsync(o => o.id == id, cancellationToken);
    }

    public async Task<Organization> AddAsync(Organization entity, CancellationToken cancellationToken = default)
    {
        await _dbContext.organizations.AddAsync(entity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<Organization> UpdateAsync(Organization entity, CancellationToken cancellationToken = default)
    {
        _dbContext.organizations.Update(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.organizations.FindAsync([id], cancellationToken);
        if (entity != null)
        {
            _dbContext.organizations.Remove(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
