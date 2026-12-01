using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;
using HeladeriaAdmin.Domain.Constantes;

namespace HeladeriaAdmin.Application.Servicios;

public interface IColchonServicio
{
    Task<ColchonResumenDto> ObtenerResumenAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovimientoColchonDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, CancellationToken cancellationToken = default);
    Task<Guid> RegistrarAsync(MovimientoColchonEscrituraDto dto, CancellationToken cancellationToken = default);
}

public sealed class ColchonServicio : IColchonServicio
{
    private readonly IColchonRepositorio _repositorio;
    private readonly IUsuarioActual _usuarioActual;

    public ColchonServicio(IColchonRepositorio repositorio, IUsuarioActual usuarioActual)
    {
        _repositorio = repositorio;
        _usuarioActual = usuarioActual;
    }

    public Task<ColchonResumenDto> ObtenerResumenAsync(CancellationToken cancellationToken = default)
        => _repositorio.ObtenerResumenAsync(cancellationToken);

    public Task<IReadOnlyList<MovimientoColchonDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, CancellationToken cancellationToken = default)
        => _repositorio.ListarAsync(desde, hasta, cancellationToken);

    public async Task<Guid> RegistrarAsync(MovimientoColchonEscrituraDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.Monto <= 0)
        {
            throw new NegocioException("El monto debe ser mayor a cero.");
        }

        if (!TiposMovimientoColchon.EsValido(dto.TipoMovimiento))
        {
            throw new NegocioException("El tipo de movimiento debe ser Ingreso o Retiro.");
        }

        if (string.IsNullOrWhiteSpace(dto.Observacion))
        {
            throw new NegocioException("La observación es obligatoria.");
        }

        dto.TipoMovimiento = TiposMovimientoColchon.Normalizar(dto.TipoMovimiento);
        dto.Observacion = dto.Observacion.Trim();

        if (string.Equals(dto.TipoMovimiento, TiposMovimientoColchon.Retiro, StringComparison.Ordinal))
        {
            var resumen = await _repositorio.ObtenerResumenAsync(cancellationToken);
            if (dto.Monto > resumen.Saldo)
            {
                throw new NegocioException("El retiro supera el saldo disponible del colchón.");
            }
        }

        return await _repositorio.RegistrarAsync(dto, _usuarioActual.NombreUsuario, cancellationToken);
    }
}
