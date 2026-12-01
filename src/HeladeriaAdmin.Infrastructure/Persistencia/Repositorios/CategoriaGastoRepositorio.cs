using System.Data;
using HeladeriaAdmin.Application.Abstracciones;
using HeladeriaAdmin.Application.DTOs;
using HeladeriaAdmin.Application.Excepciones;
using Microsoft.Data.SqlClient;

namespace HeladeriaAdmin.Infrastructure.Persistencia.Repositorios;

public sealed class CategoriaGastoRepositorio : ICategoriaGastoRepositorio
{
    private readonly SqlExecutor _sql;

    public CategoriaGastoRepositorio(HeladeriaDbContext db)
    {
        _sql = new SqlExecutor(db);
    }

    public async Task<IReadOnlyList<CategoriaGastoDto>> ListarAsync(bool soloActivas = false, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.QueryAsync(
                "usp_CategoriasGasto_Listar",
                reader => new CategoriaGastoDto
                {
                    Id = reader.GetGuid("Id"),
                    Nombre = reader.GetString("Nombre"),
                    Activa = reader.GetBoolean("Activa")
                },
                cancellationToken,
                new SqlParameter("@SoloActivas", SqlDbType.Bit) { Value = soloActivas });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task<Guid> InsertarAsync(CategoriaGastoEscrituraDto dto, string usuarioCreacion, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _sql.ExecuteWithOutputGuidAsync(
                "usp_CategoriasGasto_Insertar",
                "@NuevoId",
                cancellationToken,
                new SqlParameter("@Nombre", SqlDbType.VarChar, 100) { Value = dto.Nombre.Trim() },
                new SqlParameter("@Activa", SqlDbType.Bit) { Value = dto.Activa },
                new SqlParameter("@UsuarioCreacion", SqlDbType.VarChar, 50) { Value = usuarioCreacion },
                new SqlParameter("@NuevoId", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }

    public async Task ActualizarAsync(Guid id, CategoriaGastoEscrituraDto dto, string usuarioModificacion, CancellationToken cancellationToken = default)
    {
        try
        {
            await _sql.ExecuteAsync(
                "usp_CategoriasGasto_Actualizar",
                cancellationToken,
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id },
                new SqlParameter("@Nombre", SqlDbType.VarChar, 100) { Value = dto.Nombre.Trim() },
                new SqlParameter("@Activa", SqlDbType.Bit) { Value = dto.Activa },
                new SqlParameter("@UsuarioModificacion", SqlDbType.VarChar, 50) { Value = usuarioModificacion });
        }
        catch (Exception ex)
        {
            throw new NegocioException(SqlExecutor.GetSqlErrorMessage(ex));
        }
    }
}
