using System.Data.Common;

namespace HeladeriaAdmin.Infrastructure.Persistencia.Repositorios;

internal static class ReaderExtensions
{
    public static Guid GetGuid(this DbDataReader reader, string name)
        => reader.GetGuid(reader.GetOrdinal(name));

    public static int GetInt32(this DbDataReader reader, string name)
        => reader.GetInt32(reader.GetOrdinal(name));

    public static decimal GetDecimal(this DbDataReader reader, string name)
        => reader.GetDecimal(reader.GetOrdinal(name));

    public static bool GetBoolean(this DbDataReader reader, string name)
        => reader.GetBoolean(reader.GetOrdinal(name));

    public static string GetString(this DbDataReader reader, string name)
        => reader.GetString(reader.GetOrdinal(name));

    public static string? GetNullableString(this DbDataReader reader, string name)
    {
        var ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    public static DateOnly GetDateOnly(this DbDataReader reader, string name)
    {
        var ordinal = reader.GetOrdinal(name);
        var value = reader.GetValue(ordinal);
        return value switch
        {
            DateOnly dateOnly => dateOnly,
            DateTime dateTime => DateOnly.FromDateTime(dateTime),
            _ => DateOnly.FromDateTime(Convert.ToDateTime(value))
        };
    }

    public static DateTime GetDateTime(this DbDataReader reader, string name)
        => reader.GetDateTime(reader.GetOrdinal(name));
}
