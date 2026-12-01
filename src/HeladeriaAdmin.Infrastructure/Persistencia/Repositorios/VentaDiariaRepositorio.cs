using System.Data;
using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;
using Microsoft.Data.SqlClient;

namespace HeladeriaAdmin.Infrastructure.Persistencia.Repositorios;

public sealed class VentaDiariaRepositorio : IVentaDiariaRepositorio
{
    private readonly SqlExecutor _sql;

    public VentaDiariaRepositorio(HeladeriaDbContext db)
    {
        _sql = new SqlExecutor(db);
    }

    public async Task<IReadOnlyList<VentaDiariaDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.QueryAsync(
                "usp_VentasDiarias_Listar",
                Map,
                cancellationToken,
                new SqlParameter("@Desde", SqlDbType.Date) { Value = desde.HasValue ? desde.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value },
                new SqlParameter("@Hasta", SqlDbType.Date) { Value = hasta.HasValue ? hasta.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<VentaDiariaDto?> ObtenerAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var rows = await _sql.QueryAsync(
                "usp_VentasDiarias_Obtener",
                Map,
                cancellationToken,
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });
            return rows.FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<VentaDiariaDto?> ObtenerPorFechaAsync(DateOnly fecha, CancellationToken cancellationToken = default)
    {
        try
        {
            var rows = await _sql.QueryAsync(
                "usp_VentasDiarias_ObtenerPorFecha",
                Map,
                cancellationToken,
                new SqlParameter("@Fecha", SqlDbType.Date) { Value = fecha.ToDateTime(TimeOnly.MinValue) });
            return rows.FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<Guid> InsertarAsync(VentaDiariaEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.ExecuteWithOutputGuidAsync(
                "usp_VentasDiarias_Insertar",
                "@NuevoId",
                cancellationToken,
                new SqlParameter("@Fecha", SqlDbType.Date) { Value = dto.Fecha.ToDateTime(TimeOnly.MinValue) },
                new SqlParameter("@MontoEfectivo", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.MontoEfectivo },
                new SqlParameter("@MontoTransferencia", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.MontoTransferencia },
                new SqlParameter("@Nota", SqlDbType.VarChar, 250) { Value = (object?)dto.Nota ?? DBNull.Value },
                new SqlParameter("@UsuarioCreacion", SqlDbType.VarChar, 50) { Value = usuarioCreacion },
                new SqlParameter("@NuevoId", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task ActualizarAsync(Guid id, VentaDiariaEscrituraDto dto, string usuarioModificacion, CancellationToken cancellationToken = default)
    {
        try
        {
            await _sql.ExecuteAsync(
                "usp_VentasDiarias_Actualizar",
                cancellationToken,
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id },
                new SqlParameter("@Fecha", SqlDbType.Date) { Value = dto.Fecha.ToDateTime(TimeOnly.MinValue) },
                new SqlParameter("@MontoEfectivo", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.MontoEfectivo },
                new SqlParameter("@MontoTransferencia", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.MontoTransferencia },
                new SqlParameter("@Nota", SqlDbType.VarChar, 250) { Value = (object?)dto.Nota ?? DBNull.Value },
                new SqlParameter("@UsuarioModificacion", SqlDbType.VarChar, 50) { Value = usuarioModificacion });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    private static VentaDiariaDto Map(System.Data.Common.DbDataReader reader) => new()
    {
        Id = reader.GetGuid("Id"),
        Fecha = reader.GetDateOnly("Fecha"),
        MontoEfectivo = reader.GetDecimal("MontoEfectivo"),
        MontoTransferencia = reader.GetDecimal("MontoTransferencia"),
        Monto = reader.GetDecimal("Monto"),
        Nota = reader.GetNullableString("Nota"),
        FechaCreacion = reader.GetDateTime("FechaCreacion")
    };
}
