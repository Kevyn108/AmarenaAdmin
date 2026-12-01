using System.Data;
using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;
using Microsoft.Data.SqlClient;

namespace HeladeriaAdmin.Infrastructure.Persistencia.Repositorios;

public sealed class CierreMesRepositorio : ICierreMesRepositorio
{
    private readonly SqlExecutor _sql;

    public CierreMesRepositorio(HeladeriaDbContext db)
    {
        _sql = new SqlExecutor(db);
    }

    public async Task<IReadOnlyList<CierreMesDto>> ListarAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.QueryAsync("usp_CierresMes_Listar", MapCierre, cancellationToken);
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<CierreMesDto?> ObtenerAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var (cierres, liquidaciones) = await _sql.QueryMultipleAsync(
                "usp_CierresMes_Obtener",
                MapCierre,
                MapLiquidacion,
                cancellationToken,
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });

            var cierre = cierres.FirstOrDefault();
            if (cierre is null)
            {
                return null;
            }

            return new CierreMesDto
            {
                Id = cierre.Id,
                Anio = cierre.Anio,
                Mes = cierre.Mes,
                TotalVentas = cierre.TotalVentas,
                TotalGastos = cierre.TotalGastos,
                ResultadoNeto = cierre.ResultadoNeto,
                ReservaSiguienteMes = cierre.ReservaSiguienteMes,
                FechaCierre = cierre.FechaCierre,
                Estado = cierre.Estado,
                Liquidaciones = liquidaciones
            };
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<CierreMesDto?> ObtenerPorPeriodoAsync(int anio, int mes, CancellationToken cancellationToken = default)
    {
        try
        {
            var rows = await _sql.QueryAsync(
                "usp_CierresMes_ObtenerPorPeriodo",
                MapCierre,
                cancellationToken,
                new SqlParameter("@Anio", SqlDbType.Int) { Value = anio },
                new SqlParameter("@Mes", SqlDbType.Int) { Value = mes });
            return rows.FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<TotalesPeriodoDto> ObtenerTotalesPeriodoAsync(int anio, int mes, CancellationToken cancellationToken = default)
    {
        try
        {
            var rows = await _sql.QueryAsync(
                "usp_Totales_Periodo",
                reader => new TotalesPeriodoDto
                {
                    TotalVentas = reader.GetDecimal("TotalVentas"),
                    TotalGastos = reader.GetDecimal("TotalGastos"),
                    ResultadoNeto = reader.GetDecimal("ResultadoNeto")
                },
                cancellationToken,
                new SqlParameter("@Anio", SqlDbType.Int) { Value = anio },
                new SqlParameter("@Mes", SqlDbType.Int) { Value = mes });

            return rows.FirstOrDefault() ?? new TotalesPeriodoDto();
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task EliminarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _sql.ExecuteAsync(
                "usp_CierresMes_Eliminar",
                cancellationToken,
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<Guid> InsertarAsync(CierreMesEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default)
    {
        try
        {
            var liquidacionesTable = new DataTable();
            liquidacionesTable.Columns.Add("SocioId", typeof(Guid));
            liquidacionesTable.Columns.Add("Monto", typeof(decimal));
            foreach (var item in dto.Liquidaciones)
            {
                liquidacionesTable.Rows.Add(item.SocioId, item.Monto);
            }

            return await _sql.ExecuteWithOutputGuidAsync(
                "usp_CierresMes_Insertar",
                "@NuevoId",
                cancellationToken,
                new SqlParameter("@Anio", SqlDbType.Int) { Value = dto.Anio },
                new SqlParameter("@Mes", SqlDbType.Int) { Value = dto.Mes },
                new SqlParameter("@TotalVentas", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.TotalVentas },
                new SqlParameter("@TotalGastos", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.TotalGastos },
                new SqlParameter("@ResultadoNeto", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.ResultadoNeto },
                new SqlParameter("@ReservaSiguienteMes", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.ReservaSiguienteMes },
                new SqlParameter("@Estado", SqlDbType.VarChar, 20) { Value = dto.Estado },
                new SqlParameter("@UsuarioCreacion", SqlDbType.VarChar, 50) { Value = usuarioCreacion },
                new SqlParameter("@Liquidaciones", SqlDbType.Structured)
                {
                    TypeName = "dbo.LiquidacionCierreTipo",
                    Value = liquidacionesTable
                },
                new SqlParameter("@NuevoId", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task ReabrirAsync(Guid id, string estado, string usuarioModificacion, CancellationToken cancellationToken = default)
    {
        try
        {
            await _sql.ExecuteAsync(
                "usp_CierresMes_Reabrir",
                cancellationToken,
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id },
                new SqlParameter("@Estado", SqlDbType.VarChar, 20) { Value = estado },
                new SqlParameter("@UsuarioModificacion", SqlDbType.VarChar, 50) { Value = usuarioModificacion });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    private static CierreMesDto MapCierre(System.Data.Common.DbDataReader reader) => new()
    {
        Id = reader.GetGuid("Id"),
        Anio = reader.GetInt32("Anio"),
        Mes = reader.GetInt32("Mes"),
        TotalVentas = reader.GetDecimal("TotalVentas"),
        TotalGastos = reader.GetDecimal("TotalGastos"),
        ResultadoNeto = reader.GetDecimal("ResultadoNeto"),
        ReservaSiguienteMes = reader.GetDecimal("ReservaSiguienteMes"),
        FechaCierre = reader.GetDateTime("FechaCierre"),
        Estado = reader.GetString("Estado")
    };

    private static LiquidacionCierreDto MapLiquidacion(System.Data.Common.DbDataReader reader) => new()
    {
        Id = reader.GetGuid("Id"),
        CierreMesId = reader.GetGuid("CierreMesId"),
        SocioId = reader.GetGuid("SocioId"),
        SocioNombre = reader.GetString("SocioNombre"),
        PorcentajeParticipacion = reader.GetDecimal("PorcentajeParticipacion"),
        Monto = reader.GetDecimal("Monto")
    };
}
