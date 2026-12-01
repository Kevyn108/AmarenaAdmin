using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Abstracciones;

public interface IVentaDiariaRepositorio
{
    Task<IReadOnlyList<VentaDiariaDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, CancellationToken cancellationToken = default);
    Task<VentaDiariaDto?> ObtenerAsync(Guid id, CancellationToken cancellationToken = default);
    Task<VentaDiariaDto?> ObtenerPorFechaAsync(DateOnly fecha, CancellationToken cancellationToken = default);
    Task<Guid> InsertarAsync(VentaDiariaEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Guid id, VentaDiariaEscrituraDto dto, string usuarioModificacion, CancellationToken cancellationToken = default);
}
