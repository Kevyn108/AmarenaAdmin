using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HeladeriaAdmin.Infrastructure.Persistencia;

internal sealed class SqlExecutor
{
    private readonly HeladeriaDbContext _db;

    public SqlExecutor(HeladeriaDbContext db)
    {
        _db = db;
    }

    public async Task<List<T>> QueryAsync<T>(
        string procedureName,
        Func<DbDataReader, T> map,
        CancellationToken cancellationToken,
        params SqlParameter[] parameters)
    {
        var connection = _db.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;
        if (shouldClose)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = CreateCommand(connection, procedureName, parameters);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var results = new List<T>();
            while (await reader.ReadAsync(cancellationToken))
            {
                results.Add(map(reader));
            }

            return results;
        }
        finally
        {
            if (shouldClose)
            {
                await connection.CloseAsync();
            }
        }
    }

    public async Task<(List<T1> First, List<T2> Second)> QueryMultipleAsync<T1, T2>(
        string procedureName,
        Func<DbDataReader, T1> mapFirst,
        Func<DbDataReader, T2> mapSecond,
        CancellationToken cancellationToken,
        params SqlParameter[] parameters)
    {
        var connection = _db.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;
        if (shouldClose)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = CreateCommand(connection, procedureName, parameters);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var first = new List<T1>();
            while (await reader.ReadAsync(cancellationToken))
            {
                first.Add(mapFirst(reader));
            }

            var second = new List<T2>();
            if (await reader.NextResultAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    second.Add(mapSecond(reader));
                }
            }

            return (first, second);
        }
        finally
        {
            if (shouldClose)
            {
                await connection.CloseAsync();
            }
        }
    }

    public async Task ExecuteAsync(
        string procedureName,
        CancellationToken cancellationToken,
        params SqlParameter[] parameters)
    {
        var connection = _db.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;
        if (shouldClose)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = CreateCommand(connection, procedureName, parameters);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        finally
        {
            if (shouldClose)
            {
                await connection.CloseAsync();
            }
        }
    }

    public async Task<Guid> ExecuteWithOutputGuidAsync(
        string procedureName,
        string outputParameterName,
        CancellationToken cancellationToken,
        params SqlParameter[] parameters)
    {
        var connection = _db.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;
        if (shouldClose)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            var allParams = parameters.ToList();
            var output = allParams.FirstOrDefault(p =>
                p.ParameterName.Equals(outputParameterName, StringComparison.OrdinalIgnoreCase)
                || p.ParameterName.Equals("@" + outputParameterName, StringComparison.OrdinalIgnoreCase));

            if (output is null)
            {
                output = new SqlParameter(outputParameterName, SqlDbType.UniqueIdentifier)
                {
                    Direction = ParameterDirection.Output
                };
                allParams.Add(output);
            }
            else
            {
                output.SqlDbType = SqlDbType.UniqueIdentifier;
                output.Direction = ParameterDirection.Output;
            }

            await using var command = CreateCommand(connection, procedureName, allParams.ToArray());
            await command.ExecuteNonQueryAsync(cancellationToken);

            return output.Value is DBNull or null ? Guid.Empty : (Guid)output.Value;
        }
        finally
        {
            if (shouldClose)
            {
                await connection.CloseAsync();
            }
        }
    }

    private static DbCommand CreateCommand(DbConnection connection, string procedureName, SqlParameter[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = procedureName;
        command.CommandType = CommandType.StoredProcedure;
        if (parameters.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }

        return command;
    }

    public static string GetSqlErrorMessage(Exception ex)
    {
        if (ex is SqlException sqlEx)
        {
            return sqlEx.Number switch
            {
                2627 or 2601 => "Ya existe un registro con esos datos únicos.",
                547 => "La operación viola una relación o restricción de la base de datos.",
                _ => sqlEx.Message
            };
        }

        if (ex.InnerException is SqlException innerSql)
        {
            return GetSqlErrorMessage(innerSql);
        }

        return ex.Message;
    }
}
