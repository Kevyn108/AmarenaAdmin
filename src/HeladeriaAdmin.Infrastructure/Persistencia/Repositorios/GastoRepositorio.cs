using System.Data;
using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;
using Microsoft.Data.SqlClient;

namespace HeladeriaAdmin.Infrastructure.Persistencia.Repositorios;

public sealed class GastoRepositorio : IGastoRepositorio
{
    private readonly SqlExecutor _sql;

    public GastoRepositorio(HeladeriaDbContext db)
    {
        _sql = new SqlExecutor(db);
    }

    public async Task<IReadOnlyList<GastoDto>> ListarAsync(DateOnly? desde = null, DateOnly? hasta = null, bool incluirAnulados = false, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.QueryAsync(
                "usp_Gastos_Listar",
                Map,
                cancellationToken,
                new SqlParameter("@Desde", SqlDbType.Date) { Value = desde.HasValue ? desde.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value },
                new SqlParameter("@Hasta", SqlDbType.Date) { Value = hasta.HasValue ? hasta.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value },
                new SqlParameter("@IncluirAnulados", SqlDbType.Bit) { Value = incluirAnulados });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<GastoDto?> ObtenerAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var rows = await _sql.QueryAsync(
                "usp_Gastos_Obtener",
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

    public async Task<Guid> InsertarAsync(GastoEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.ExecuteWithOutputGuidAsync(
                "usp_Gastos_Insertar",
                "@NuevoId",
                cancellationToken,
                new SqlParameter("@Fecha", SqlDbType.Date) { Value = dto.Fecha.ToDateTime(TimeOnly.MinValue) },
                new SqlParameter("@CategoriaGastoId", SqlDbType.UniqueIdentifier) { Value = dto.CategoriaGastoId },
                new SqlParameter("@Descripcion", SqlDbType.VarChar, 250) { Value = dto.Descripcion.Trim() },
                new SqlParameter("@Monto", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.Monto },
                new SqlParameter("@FormaPago", SqlDbType.VarChar, 20) { Value = dto.FormaPago },
                new SqlParameter("@UsuarioCreacion", SqlDbType.VarChar, 50) { Value = usuarioCreacion },
                new SqlParameter("@NuevoId", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task ActualizarAsync(Guid id, GastoEscrituraDto dto, string usuarioModificacion, CancellationToken cancellationToken = default)
    {
        try
        {
            await _sql.ExecuteAsync(
                "usp_Gastos_Actualizar",
                cancellationToken,
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id },
                new SqlParameter("@Fecha", SqlDbType.Date) { Value = dto.Fecha.ToDateTime(TimeOnly.MinValue) },
                new SqlParameter("@CategoriaGastoId", SqlDbType.UniqueIdentifier) { Value = dto.CategoriaGastoId },
                new SqlParameter("@Descripcion", SqlDbType.VarChar, 250) { Value = dto.Descripcion.Trim() },
                new SqlParameter("@Monto", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.Monto },
                new SqlParameter("@FormaPago", SqlDbType.VarChar, 20) { Value = dto.FormaPago },
                new SqlParameter("@UsuarioModificacion", SqlDbType.VarChar, 50) { Value = usuarioModificacion });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task AnularAsync(Guid id, string usuarioModificacion, CancellationToken cancellationToken = default)
    {
        try
        {
            await _sql.ExecuteAsync(
                "usp_Gastos_Anular",
                cancellationToken,
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id },
                new SqlParameter("@UsuarioModificacion", SqlDbType.VarChar, 50) { Value = usuarioModificacion });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    private static GastoDto Map(System.Data.Common.DbDataReader reader) => new()
    {
        Id = reader.GetGuid("Id"),
        Fecha = reader.GetDateOnly("Fecha"),
        CategoriaGastoId = reader.GetGuid("CategoriaGastoId"),
        CategoriaNombre = reader.GetString("CategoriaNombre"),
        Descripcion = reader.GetString("Descripcion"),
        Monto = reader.GetDecimal("Monto"),
        FormaPago = reader.GetString("FormaPago"),
        FechaCreacion = reader.GetDateTime("FechaCreacion"),
        Anulado = reader.GetBoolean("Anulado")
    };
}
