using FluentValidation;
using Kume.Administracion.Application.Mapper;
using Kume.Administracion.Application.Service;
using Kume.Administracion.Application.Validator;
using Kume.Administracion.Domain.Dto;
using Kume.Administracion.Domain.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace Kume.Administracion.Application;

public static class AdministracionApplicationDependencyInjection
{
    public static void InjectDependencies(IServiceCollection services)
    {
        InjectServices(services);
        InjectValidators(services);
        InjectAutoMapper(services);
    }

    private static void InjectServices(IServiceCollection services)
    {
        services.AddScoped<IOrganizationService, OrganizationService>();
    }

    private static void InjectValidators(IServiceCollection services)
    {
        services.AddScoped<IValidator<CreateOrganizationDto>, CreateOrganizationDtoValidator>();
        services.AddScoped<IValidator<UpdateOrganizationDto>, UpdateOrganizationDtoValidator>();
    }

    private static void InjectAutoMapper(IServiceCollection services)
    {
        services.AddAutoMapper(typeof(OrganizationMapper));
    }
}
