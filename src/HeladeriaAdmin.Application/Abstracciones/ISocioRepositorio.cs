using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Abstracciones;

public interface ISocioRepositorio
{
    Task<IReadOnlyList<SocioDto>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default);
    Task<Guid> InsertarAsync(SocioEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Guid id, SocioEscrituraDto dto, string usuarioModificacion, CancellationToken cancellationToken = default);
}
