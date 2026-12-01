using System.Data;
using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;
using Microsoft.Data.SqlClient;

namespace HeladeriaAdmin.Infrastructure.Persistencia.Repositorios;

public sealed class DashboardRepositorio : IDashboardRepositorio
{
    private readonly SqlExecutor _sql;

    public DashboardRepositorio(HeladeriaDbContext db)
    {
        _sql = new SqlExecutor(db);
    }

    public async Task<DashboardCompletoDto> ObtenerCompletoAsync(DateOnly fechaReferencia, CancellationToken cancellationToken = default)
    {
        try
        {
            var (totales, serie) = await _sql.QueryMultipleAsync(
                "usp_Dashboard_Totales",
                reader => new DashboardTotalesDto
                {
                    GastosDia = reader.GetDecimal("GastosDia"),
                    VentasDia = reader.GetDecimal("VentasDia"),
                    UtilidadDia = reader.GetDecimal("UtilidadDia"),
                    GastosMes = reader.GetDecimal("GastosMes"),
                    VentasMes = reader.GetDecimal("VentasMes"),
                    GastosEfectivoMes = reader.GetDecimal("GastosEfectivoMes"),
                    GastosTransferenciaMes = reader.GetDecimal("GastosTransferenciaMes"),
                    VentasEfectivoMes = reader.GetDecimal("VentasEfectivoMes"),
                    VentasTransferenciaMes = reader.GetDecimal("VentasTransferenciaMes"),
                    ResultadoNetoMes = reader.GetDecimal("ResultadoNetoMes"),
                    MargenMesPorcentaje = reader.GetDecimal("MargenMesPorcentaje"),
                    PromedioVentaDiaria = reader.GetDecimal("PromedioVentaDiaria"),
                    DiasConVenta = reader.GetInt32("DiasConVenta"),
                    DiasConGasto = reader.GetInt32("DiasConGasto"),
                    DiaDelMes = reader.GetInt32("DiaDelMes"),
                    DiasDelMes = reader.GetInt32("DiasDelMes"),
                    SaldoColchon = reader.GetDecimal("SaldoColchon")
                },
                reader => new DashboardDiaDto
                {
                    Fecha = reader.GetDateOnly("Fecha"),
                    Ventas = reader.GetDecimal("Ventas"),
                    Gastos = reader.GetDecimal("Gastos"),
                    Utilidad = reader.GetDecimal("Utilidad")
                },
                cancellationToken,
                new SqlParameter("@FechaReferencia", SqlDbType.Date) { Value = fechaReferencia.ToDateTime(TimeOnly.MinValue) });

            return new DashboardCompletoDto
            {
                Totales = totales.FirstOrDefault() ?? new DashboardTotalesDto(),
                SerieDiaria = serie
            };
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }
}
