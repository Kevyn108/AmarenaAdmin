using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;
using HeladeriaAdmin.Domain.Entidades;

namespace HeladeriaAdmin.Application.Servicios;

public interface ICierreMesServicio
{
    Task<IReadOnlyList<CierreMesDto>> ListarAsync(CancellationToken cancellationToken = default);
    Task<CierreMesDto?> ObtenerAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CierreVistaPreviaDto> VistaPreviaAsync(int anio, int mes, decimal reservaSiguienteMes = 0, CancellationToken cancellationToken = default);
    Task<Guid> GenerarAsync(int anio, int mes, decimal reservaSiguienteMes = 0, CancellationToken cancellationToken = default);
    Task ReabrirAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class CierreMesServicio : ICierreMesServicio
{
    private readonly ICierreMesRepositorio _cierres;
    private readonly ISocioRepositorio _socios;
    private readonly IUsuarioActual _usuarioActual;

    public CierreMesServicio(
        ICierreMesRepositorio cierres,
        ISocioRepositorio socios,
        IUsuarioActual usuarioActual)
    {
        _cierres = cierres;
        _socios = socios;
        _usuarioActual = usuarioActual;
    }

    public Task<IReadOnlyList<CierreMesDto>> ListarAsync(CancellationToken cancellationToken = default)
        => _cierres.ListarAsync(cancellationToken);

    public Task<CierreMesDto?> ObtenerAsync(Guid id, CancellationToken cancellationToken = default)
        => _cierres.ObtenerAsync(id, cancellationToken);

    public async Task<CierreVistaPreviaDto> VistaPreviaAsync(int anio, int mes, decimal reservaSiguienteMes = 0, CancellationToken cancellationToken = default)
    {
        ValidarPeriodo(anio, mes);

        var totales = await _cierres.ObtenerTotalesPeriodoAsync(anio, mes, cancellationToken);
        var reserva = ValidarYNormalizarReserva(reservaSiguienteMes, totales.ResultadoNeto);
        var totalALiquidar = totales.ResultadoNeto - reserva;

        var sociosActivos = await _socios.ListarAsync(soloActivos: true, cancellationToken);
        var suma = sociosActivos.Sum(s => s.PorcentajeParticipacion);

        var liquidaciones = sociosActivos
            .Select(s => new LiquidacionCierreDto
            {
                SocioId = s.Id,
                SocioNombre = s.Nombre,
                PorcentajeParticipacion = s.PorcentajeParticipacion,
                Monto = LiquidacionCalculator.CalcularMonto(totalALiquidar, s.PorcentajeParticipacion)
            })
            .ToList();

        return new CierreVistaPreviaDto
        {
            Anio = anio,
            Mes = mes,
            TotalVentas = totales.TotalVentas,
            TotalGastos = totales.TotalGastos,
            ResultadoNeto = totales.ResultadoNeto,
            ReservaSiguienteMes = reserva,
            TotalALiquidar = totalALiquidar,
            SumaPorcentajesActivos = suma,
            Liquidaciones = liquidaciones
        };
    }

    public async Task<Guid> GenerarAsync(int anio, int mes, decimal reservaSiguienteMes = 0, CancellationToken cancellationToken = default)
    {
        ValidarPeriodo(anio, mes);

        var existente = await _cierres.ObtenerPorPeriodoAsync(anio, mes, cancellationToken);
        if (existente is not null && existente.Estado == EstadosCierreMes.Cerrado)
        {
            throw new NegocioException("Ya existe un cierre cerrado para ese mes.");
        }

        var preview = await VistaPreviaAsync(anio, mes, reservaSiguienteMes, cancellationToken);
        if (preview.Liquidaciones.Count == 0)
        {
            throw new NegocioException("Debe existir al menos un socio activo para liquidar.");
        }

        if (preview.SumaPorcentajesActivos != 100m)
        {
            throw new NegocioException("Los porcentajes de socios activos deben sumar 100.");
        }

        if (existente is not null && existente.Estado == EstadosCierreMes.Reabierto)
        {
            await _cierres.EliminarAsync(existente.Id, cancellationToken);
        }

        return await _cierres.InsertarAsync(new CierreMesEscrituraDto
        {
            Anio = anio,
            Mes = mes,
            TotalVentas = preview.TotalVentas,
            TotalGastos = preview.TotalGastos,
            ResultadoNeto = preview.ResultadoNeto,
            ReservaSiguienteMes = preview.ReservaSiguienteMes,
            Estado = EstadosCierreMes.Cerrado,
            Liquidaciones = preview.Liquidaciones
                .Select(l => new LiquidacionEscrituraDto
                {
                    SocioId = l.SocioId,
                    Monto = l.Monto
                })
                .ToList()
        }, _usuarioActual.NombreUsuario, cancellationToken);
    }

    public async Task ReabrirAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            throw new NegocioException("Identificador de cierre inválido.");
        }

        var cierre = await _cierres.ObtenerAsync(id, cancellationToken)
            ?? throw new NegocioException("El cierre no existe.");

        if (cierre.Estado == EstadosCierreMes.Reabierto)
        {
            throw new NegocioException("El cierre ya está reabierto.");
        }

        await _cierres.ReabrirAsync(id, EstadosCierreMes.Reabierto, _usuarioActual.NombreUsuario, cancellationToken);
    }

    private static decimal ValidarYNormalizarReserva(decimal reservaSiguienteMes, decimal resultadoNeto)
    {
        if (reservaSiguienteMes < 0)
        {
            throw new NegocioException("La reserva del mes siguiente no puede ser negativa.");
        }

        if (resultadoNeto <= 0 && reservaSiguienteMes > 0)
        {
            throw new NegocioException("No se puede dejar reserva cuando el resultado neto no es positivo.");
        }

        if (reservaSiguienteMes > resultadoNeto)
        {
            throw new NegocioException("La reserva no puede superar el resultado neto.");
        }

        return reservaSiguienteMes;
    }

    private static void ValidarPeriodo(int anio, int mes)
    {
        if (anio < 2000 || anio > 2100)
        {
            throw new NegocioException("Año inválido.");
        }

        if (mes is < 1 or > 12)
        {
            throw new NegocioException("El mes debe estar entre 1 y 12.");
        }
    }
}
