using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Infrastructure.Persistencia;
using HeladeriaAdmin.Infrastructure.Persistencia.Repositorios;
using HeladeriaAdmin.Infrastructure.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HeladeriaAdmin.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("HeladeriaDb")
            ?? throw new InvalidOperationException("Falta ConnectionStrings:HeladeriaDb en la configuración.");

        services.AddDbContext<HeladeriaDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddHttpContextAccessor();
        services.AddSingleton<IHashClaveServicio, Sha256HashClaveServicio>();
        services.AddScoped<IUsuarioActual, UsuarioActualHttp>();
        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        services.AddScoped<ICategoriaGastoRepositorio, CategoriaGastoRepositorio>();
        services.AddScoped<IGastoRepositorio, GastoRepositorio>();
        services.AddScoped<IVentaDiariaRepositorio, VentaDiariaRepositorio>();
        services.AddScoped<ISocioRepositorio, SocioRepositorio>();
        services.AddScoped<ICierreMesRepositorio, CierreMesRepositorio>();
        services.AddScoped<IColchonRepositorio, ColchonRepositorio>();
        services.AddScoped<IDashboardRepositorio, DashboardRepositorio>();

        return services;
    }
}
