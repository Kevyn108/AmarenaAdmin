using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;

namespace HeladeriaAdmin.Application.Servicios;

public interface ICategoriaGastoServicio
{
    Task<IReadOnlyList<CategoriaGastoDto>> ListarAsync(bool soloActivas = false, CancellationToken cancellationToken = default);
    Task<Guid> CrearAsync(CategoriaGastoEscrituraDto dto, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Guid id, CategoriaGastoEscrituraDto dto, CancellationToken cancellationToken = default);
}

public sealed class CategoriaGastoServicio : ICategoriaGastoServicio
{
    private readonly ICategoriaGastoRepositorio _repositorio;
    private readonly IUsuarioActual _usuarioActual;

    public CategoriaGastoServicio(ICategoriaGastoRepositorio repositorio, IUsuarioActual usuarioActual)
    {
        _repositorio = repositorio;
        _usuarioActual = usuarioActual;
    }

    public Task<IReadOnlyList<CategoriaGastoDto>> ListarAsync(bool soloActivas = false, CancellationToken cancellationToken = default)
        => _repositorio.ListarAsync(soloActivas, cancellationToken);

    public async Task<Guid> CrearAsync(CategoriaGastoEscrituraDto dto, CancellationToken cancellationToken = default)
    {
        await ValidarAsync(dto, null, cancellationToken);
        return await _repositorio.InsertarAsync(dto, _usuarioActual.NombreUsuario, cancellationToken);
    }

    public async Task ActualizarAsync(Guid id, CategoriaGastoEscrituraDto dto, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            throw new NegocioException("Identificador de categoría inválido.");
        }

        await ValidarAsync(dto, id, cancellationToken);
        await _repositorio.ActualizarAsync(id, dto, _usuarioActual.NombreUsuario, cancellationToken);
    }

    private async Task ValidarAsync(CategoriaGastoEscrituraDto dto, Guid? idActual, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
        {
            throw new NegocioException("El nombre de la categoría es obligatorio.");
        }

        var existentes = await _repositorio.ListarAsync(cancellationToken: cancellationToken);
        if (existentes.Any(c =>
                c.Nombre.Equals(dto.Nombre.Trim(), StringComparison.OrdinalIgnoreCase)
                && (!idActual.HasValue || c.Id != idActual.Value)))
        {
            throw new NegocioException("Ya existe una categoría con ese nombre.");
        }
    }
}
