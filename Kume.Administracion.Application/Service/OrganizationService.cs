using Ardalis.Result;
using AutoMapper;
using FluentValidation;
using Kume.Administracion.Domain.Dto;
using Kume.Administracion.Domain.Interface;
using Kume.Administracion.Domain.Models;

namespace Kume.Administracion.Application.Service;

public class OrganizationService(
    IOrganizationRepository organizationRepository,
    IMapper mapper,
    IValidator<CreateOrganizationDto> createValidator,
    IValidator<UpdateOrganizationDto> updateValidator) : IOrganizationService
{
    public async Task<Result<OrganizationDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await organizationRepository.GetByIdAsync(id, cancellationToken);

        if (entity is null)
            return Result<OrganizationDto>.NotFound($"No se encontró la organización con Id {id}.");

        var dto = mapper.Map<OrganizationDto>(entity);
        return Result.Success(dto);
    }

    public async Task<Result<OrganizationDto>> CreateAsync(CreateOrganizationDto dto, CancellationToken cancellationToken = default)
    {
        var validationResult = await createValidator.ValidateAsync(dto, cancellationToken);

        if (!validationResult.IsValid)
        {
            var validationErrors = validationResult.Errors
                .Select(e => new Ardalis.Result.ValidationError(e.PropertyName, e.ErrorMessage, e.ErrorCode, Ardalis.Result.ValidationSeverity.Error))
                .ToList();
            return Result<OrganizationDto>.Invalid(validationErrors);
        }

        var entity = mapper.Map<Organization>(dto);
        entity.created_at = DateTime.UtcNow;
        var saved = await organizationRepository.AddAsync(entity, cancellationToken);
        var resultDto = mapper.Map<OrganizationDto>(saved);
        return Result.Success(resultDto);
    }

    public async Task<Result<OrganizationDto>> UpdateAsync(int id, UpdateOrganizationDto dto, CancellationToken cancellationToken = default)
    {
        var validationResult = await updateValidator.ValidateAsync(dto, cancellationToken);

        if (!validationResult.IsValid)
        {
            var validationErrors = validationResult.Errors
                .Select(e => new Ardalis.Result.ValidationError(e.PropertyName, e.ErrorMessage, e.ErrorCode, Ardalis.Result.ValidationSeverity.Error))
                .ToList();
            return Result<OrganizationDto>.Invalid(validationErrors);
        }

        var existing = await organizationRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Result<OrganizationDto>.NotFound($"No se encontró la organización con Id {id}.");

        mapper.Map(dto, existing);
        var updated = await organizationRepository.UpdateAsync(existing, cancellationToken);
        var resultDto = mapper.Map<OrganizationDto>(updated);
        return Result.Success(resultDto);
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await organizationRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return Result.NotFound($"No se encontró la organización con Id {id}.");

        await organizationRepository.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }
}
