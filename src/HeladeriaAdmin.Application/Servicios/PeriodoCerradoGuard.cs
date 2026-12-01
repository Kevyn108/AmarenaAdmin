using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.Excepciones;
using HeladeriaAdmin.Domain.Entidades;

namespace HeladeriaAdmin.Application.Servicios;

internal static class PeriodoCerradoGuard
{
    public static async Task AsegurarAbiertoAsync(
        ICierreMesRepositorio cierres,
        DateOnly fecha,
        CancellationToken cancellationToken)
    {
        var cierre = await cierres.ObtenerPorPeriodoAsync(fecha.Year, fecha.Month, cancellationToken);
        if (cierre is not null && cierre.Estado == EstadosCierreMes.Cerrado)
        {
            throw new NegocioException("No se pueden modificar movimientos de un mes cerrado.");
        }
    }
}
