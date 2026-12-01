using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Servicios;

public interface IDashboardServicio
{
    Task<DashboardCompletoDto> ObtenerCompletoAsync(DateOnly? fechaReferencia = null, CancellationToken cancellationToken = default);
}

public sealed class DashboardServicio : IDashboardServicio
{
    private readonly IDashboardRepositorio _repositorio;

    public DashboardServicio(IDashboardRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public Task<DashboardCompletoDto> ObtenerCompletoAsync(DateOnly? fechaReferencia = null, CancellationToken cancellationToken = default)
        => _repositorio.ObtenerCompletoAsync(fechaReferencia ?? DateOnly.FromDateTime(DateTime.Today), cancellationToken);
}
