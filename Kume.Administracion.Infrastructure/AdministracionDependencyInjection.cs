using Kume.Administracion.Domain.Interface;
using Kume.Administracion.Infrastructure.Data;
using Kume.Administracion.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kume.Administracion.Infrastructure;

public static class AdministracionDependencyInjection
{
    public static void InjectDependencies(IServiceCollection services, IConfiguration configuration)
    {
        InjectDatabase(services, configuration);
        InjectRepositories(services);
    }

    private static void InjectDatabase(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("KumeDb");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("La cadena de conexión 'KumeDb' no se encontró en la configuración.");
        }

        services.AddDbContext<AdministracionDbContext>(options =>
        {
            options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString),
                mySqlOptions =>
                {
                    mySqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                }
            );
        });
    }

    private static void InjectRepositories(IServiceCollection services)
    {
        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
    }
}
