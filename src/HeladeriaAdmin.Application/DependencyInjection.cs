using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.Servicios;
using Microsoft.Extensions.DependencyInjection;

namespace HeladeriaAdmin.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAutenticacionServicio, AutenticacionServicio>();
        services.AddScoped<ICategoriaGastoServicio, CategoriaGastoServicio>();
        services.AddScoped<IGastoServicio, GastoServicio>();
        services.AddScoped<IVentaDiariaServicio, VentaDiariaServicio>();
        services.AddScoped<ISocioServicio, SocioServicio>();
        services.AddScoped<ICierreMesServicio, CierreMesServicio>();
        services.AddScoped<IColchonServicio, ColchonServicio>();
        services.AddScoped<IDashboardServicio, DashboardServicio>();
        return services;
    }
}
