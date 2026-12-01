using HeladeriaAdmin.Application.DTOs;

namespace HeladeriaAdmin.Application.Abstracciones;

public interface ICategoriaGastoRepositorio
{
    Task<IReadOnlyList<CategoriaGastoDto>> ListarAsync(bool soloActivas = false, CancellationToken cancellationToken = default);
    Task<Guid> InsertarAsync(CategoriaGastoEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Guid id, CategoriaGastoEscrituraDto dto, string usuarioModificacion, CancellationToken cancellationToken = default);
}
