using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Abstracciones;

public interface IGastoRepositorio
{
    Task<IReadOnlyList<GastoDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, bool incluirAnulados = false, CancellationToken cancellationToken = default);
    Task<GastoDto?> ObtenerAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> InsertarAsync(GastoEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Guid id, GastoEscrituraDto dto, string usuarioModificacion, CancellationToken cancellationToken = default);
    Task AnularAsync(Guid id, string usuarioModificacion, CancellationToken cancellationToken = default);
}
