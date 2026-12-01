using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;

namespace HeladeriaAdmin.Application.Servicios;

public interface ISocioServicio
{
    Task<IReadOnlyList<SocioDto>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default);
    Task<Guid> CrearAsync(SocioEscrituraDto dto, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Guid id, SocioEscrituraDto dto, CancellationToken cancellationToken = default);
}

public sealed class SocioServicio : ISocioServicio
{
    private readonly ISocioRepositorio _repositorio;
    private readonly IUsuarioActual _usuarioActual;

    public SocioServicio(ISocioRepositorio repositorio, IUsuarioActual usuarioActual)
    {
        _repositorio = repositorio;
        _usuarioActual = usuarioActual;
    }

    public Task<IReadOnlyList<SocioDto>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        => _repositorio.ListarAsync(soloActivos, cancellationToken);

    public Task<Guid> CrearAsync(SocioEscrituraDto dto, CancellationToken cancellationToken = default)
    {
        Validar(dto);
        return _repositorio.InsertarAsync(dto, _usuarioActual.NombreUsuario, cancellationToken);
    }

    public Task ActualizarAsync(Guid id, SocioEscrituraDto dto, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            throw new NegocioException("Identificador de socio inválido.");
        }

        Validar(dto);
        return _repositorio.ActualizarAsync(id, dto, _usuarioActual.NombreUsuario, cancellationToken);
    }

    private static void Validar(SocioEscrituraDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
        {
            throw new NegocioException("El nombre del socio es obligatorio.");
        }

        if (dto.PorcentajeParticipacion < 0 || dto.PorcentajeParticipacion > 100)
        {
            throw new NegocioException("El porcentaje debe estar entre 0 y 100.");
        }
    }
}
