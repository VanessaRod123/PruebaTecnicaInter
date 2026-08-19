using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PruebaTecnicaInter.Application.Interfaces;
using PruebaTecnicaInter.Application.Servicios;
using PruebaTecnicaInter.Domain.Interfaces;
using PruebaTecnicaInter.Infrastructure.Contexto;
using PruebaTecnicaInter.Infrastructure.Repositorios;

namespace PruebaTecnicaInter.Infrastructure.API.Extensiones;

public static class ExtensionesInyeccionDependencias
{
    public static IServiceCollection AgregarServiciosAplicacion(this IServiceCollection services)
    {
        services.AddScoped<IEstudianteServicio, EstudianteServicio>();
        services.AddScoped<IMateriaServicio, MateriaServicio>();
        services.AddScoped<IProfesorServicio, ProfesorServicio>();

        return services;
    }

    public static IServiceCollection AgregarServiciosInfraestructura(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Cadena de conexión 'DefaultConnection' no encontrada en appsettings.json.");

        // Configuración de Entity Framework Core con SQL Server
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlServerOptions =>
            {
                sqlServerOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
            });
        });

        // Repositorios y Unidad de Trabajo
        services.AddScoped<IEstudianteRepositorio, EstudianteRepositorio>();
        services.AddScoped<IMateriaRepositorio, MateriaRepositorio>();
        services.AddScoped<IProfesorRepositorio, ProfesorRepositorio>();
        services.AddScoped<IInscripcionRepositorio, InscripcionRepositorio>();
        services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();

        return services;
    }
}
