using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Abstracciones;

public interface IColchonRepositorio
{
    Task<ColchonResumenDto> ObtenerResumenAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovimientoColchonDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, CancellationToken cancellationToken = default);
    Task<Guid> RegistrarAsync(MovimientoColchonEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default);
}
