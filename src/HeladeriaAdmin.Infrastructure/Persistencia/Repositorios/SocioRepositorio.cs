using System.Data;
using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;
using Microsoft.Data.SqlClient;

namespace HeladeriaAdmin.Infrastructure.Persistencia.Repositorios;

public sealed class SocioRepositorio : ISocioRepositorio
{
    private readonly SqlExecutor _sql;

    public SocioRepositorio(HeladeriaDbContext db)
    {
        _sql = new SqlExecutor(db);
    }

    public async Task<IReadOnlyList<SocioDto>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.QueryAsync(
                "usp_Socios_Listar",
                reader => new SocioDto
                {
                    Id = reader.GetGuid("Id"),
                    Nombre = reader.GetString("Nombre"),
                    PorcentajeParticipacion = reader.GetDecimal("PorcentajeParticipacion"),
                    Activo = reader.GetBoolean("Activo")
                },
                cancellationToken,
                new SqlParameter("@SoloActivos", SqlDbType.Bit) { Value = soloActivos });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<Guid> InsertarAsync(SocioEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.ExecuteWithOutputGuidAsync(
                "usp_Socios_Insertar",
                "@NuevoId",
                cancellationToken,
                new SqlParameter("@Nombre", SqlDbType.VarChar, 100) { Value = dto.Nombre.Trim() },
                new SqlParameter("@PorcentajeParticipacion", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = dto.PorcentajeParticipacion },
                new SqlParameter("@Activo", SqlDbType.Bit) { Value = dto.Activo },
                new SqlParameter("@UsuarioCreacion", SqlDbType.VarChar, 50) { Value = usuarioCreacion },
                new SqlParameter("@NuevoId", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task ActualizarAsync(Guid id, SocioEscrituraDto dto, string usuarioModificacion, CancellationToken cancellationToken = default)
    {
        try
        {
            await _sql.ExecuteAsync(
                "usp_Socios_Actualizar",
                cancellationToken,
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id },
                new SqlParameter("@Nombre", SqlDbType.VarChar, 100) { Value = dto.Nombre.Trim() },
                new SqlParameter("@PorcentajeParticipacion", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = dto.PorcentajeParticipacion },
                new SqlParameter("@Activo", SqlDbType.Bit) { Value = dto.Activo },
                new SqlParameter("@UsuarioModificacion", SqlDbType.VarChar, 50) { Value = usuarioModificacion });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }
}
