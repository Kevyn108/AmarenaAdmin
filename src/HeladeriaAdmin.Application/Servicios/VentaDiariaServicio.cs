using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;

namespace HeladeriaAdmin.Application.Servicios;

public interface IVentaDiariaServicio
{
    Task<IReadOnlyList<VentaDiariaDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, CancellationToken cancellationToken = default);
    Task<Guid> CrearAsync(VentaDiariaEscrituraDto dto, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Guid id, VentaDiariaEscrituraDto dto, CancellationToken cancellationToken = default);
}

public sealed class VentaDiariaServicio : IVentaDiariaServicio
{
    private readonly IVentaDiariaRepositorio _repositorio;
    private readonly ICierreMesRepositorio _cierres;
    private readonly IUsuarioActual _usuarioActual;

    public VentaDiariaServicio(
        IVentaDiariaRepositorio repositorio,
        ICierreMesRepositorio cierres,
        IUsuarioActual usuarioActual)
    {
        _repositorio = repositorio;
        _cierres = cierres;
        _usuarioActual = usuarioActual;
    }

    public Task<IReadOnlyList<VentaDiariaDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, CancellationToken cancellationToken = default)
        => _repositorio.ListarAsync(desde, hasta, cancellationToken);

    public async Task<Guid> CrearAsync(VentaDiariaEscrituraDto dto, CancellationToken cancellationToken = default)
    {
        Validar(dto);
        await PeriodoCerradoGuard.AsegurarAbiertoAsync(_cierres, dto.Fecha, cancellationToken);

        var existente = await _repositorio.ObtenerPorFechaAsync(dto.Fecha, cancellationToken);
        if (existente is not null)
        {
            throw new NegocioException("Ya existe una venta Z para esa fecha.");
        }

        return await _repositorio.InsertarAsync(dto, _usuarioActual.NombreUsuario, cancellationToken);
    }

    public async Task ActualizarAsync(Guid id, VentaDiariaEscrituraDto dto, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            throw new NegocioException("Identificador de venta inválido.");
        }

        var actual = await _repositorio.ObtenerAsync(id, cancellationToken)
            ?? throw new NegocioException("La venta Z no existe.");

        Validar(dto);
        await PeriodoCerradoGuard.AsegurarAbiertoAsync(_cierres, actual.Fecha, cancellationToken);
        await PeriodoCerradoGuard.AsegurarAbiertoAsync(_cierres, dto.Fecha, cancellationToken);

        var otraMismaFecha = await _repositorio.ObtenerPorFechaAsync(dto.Fecha, cancellationToken);
        if (otraMismaFecha is not null && otraMismaFecha.Id != id)
        {
            throw new NegocioException("Ya existe una venta Z para esa fecha.");
        }

        await _repositorio.ActualizarAsync(id, dto, _usuarioActual.NombreUsuario, cancellationToken);
    }

    private static void Validar(VentaDiariaEscrituraDto dto)
    {
        if (dto.MontoEfectivo < 0 || dto.MontoTransferencia < 0)
        {
            throw new NegocioException("Los montos de la venta Z no pueden ser negativos.");
        }

        if (dto.Monto <= 0)
        {
            throw new NegocioException("La venta Z debe tener al menos un monto en efectivo o transferencia.");
        }
    }
}
