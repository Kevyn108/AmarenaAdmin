using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Abstracciones;

public interface IDashboardRepositorio
{
    Task<DashboardCompletoDto> ObtenerCompletoAsync(DateOnly fechaReferencia, CancellationToken cancellationToken = default);
}
