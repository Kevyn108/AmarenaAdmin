using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Abstracciones;

public interface ICierreMesRepositorio
{
    Task<IReadOnlyList<CierreMesDto>> ListarAsync(CancellationToken cancellationToken = default);
    Task<CierreMesDto?> ObtenerAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CierreMesDto?> ObtenerPorPeriodoAsync(int anio, int mes, CancellationToken cancellationToken = default);
    Task<TotalesPeriodoDto> ObtenerTotalesPeriodoAsync(int anio, int mes, CancellationToken cancellationToken = default);
    Task EliminarAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> InsertarAsync(CierreMesEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default);
    Task ReabrirAsync(Guid id, string estado, string usuarioModificacion, CancellationToken cancellationToken = default);
}
