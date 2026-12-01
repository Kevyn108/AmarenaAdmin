using System.Data;
using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;
using Microsoft.Data.SqlClient;

namespace HeladeriaAdmin.Infrastructure.Persistencia.Repositorios;

public sealed class ColchonRepositorio : IColchonRepositorio
{
    private readonly SqlExecutor _sql;

    public ColchonRepositorio(HeladeriaDbContext db)
    {
        _sql = new SqlExecutor(db);
    }

    public async Task<ColchonResumenDto> ObtenerResumenAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var rows = await _sql.QueryAsync(
                "usp_Colchon_ObtenerResumen",
                reader => new ColchonResumenDto
                {
                    Saldo = reader.GetDecimal("Saldo"),
                    TotalIngresos = reader.GetDecimal("TotalIngresos"),
                    TotalRetiros = reader.GetDecimal("TotalRetiros")
                },
                cancellationToken);

            return rows.FirstOrDefault() ?? new ColchonResumenDto();
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<IReadOnlyList<MovimientoColchonDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.QueryAsync(
                "usp_Colchon_Listar",
                reader => new MovimientoColchonDto
                {
                    Id = reader.GetGuid("Id"),
                    Fecha = reader.GetDateOnly("Fecha"),
                    TipoMovimiento = reader.GetString("TipoMovimiento"),
                    Monto = reader.GetDecimal("Monto"),
                    Observacion = reader.GetString("Observacion"),
                    FechaCreacion = reader.GetDateTime("FechaCreacion")
                },
                cancellationToken,
                new SqlParameter("@Desde", SqlDbType.Date) { Value = desde.HasValue ? desde.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value },
                new SqlParameter("@Hasta", SqlDbType.Date) { Value = hasta.HasValue ? hasta.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<Guid> RegistrarAsync(MovimientoColchonEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.ExecuteWithOutputGuidAsync(
                "usp_Colchon_Registrar",
                "@NuevoId",
                cancellationToken,
                new SqlParameter("@Fecha", SqlDbType.Date) { Value = dto.Fecha.ToDateTime(TimeOnly.MinValue) },
                new SqlParameter("@TipoMovimiento", SqlDbType.VarChar, 20) { Value = dto.TipoMovimiento },
                new SqlParameter("@Monto", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.Monto },
                new SqlParameter("@Observacion", SqlDbType.VarChar, 250) { Value = dto.Observacion.Trim() },
                new SqlParameter("@UsuarioCreacion", SqlDbType.VarChar, 50) { Value = usuarioCreacion },
                new SqlParameter("@NuevoId", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }
}
