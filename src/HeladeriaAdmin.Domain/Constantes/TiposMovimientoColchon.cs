namespace HeladeriaAdmin.Domain.Constantes;

public static class TiposMovimientoColchon
{
    public const string Ingreso = "Ingreso";
    public const string Retiro = "Retiro";

    public static readonly IReadOnlyList<string> Todos = [Ingreso, Retiro];

    public static bool EsValido(string? valor)
        => !string.IsNullOrWhiteSpace(valor)
           && Todos.Any(x => string.Equals(x, valor.Trim(), StringComparison.OrdinalIgnoreCase));

    public static string Normalizar(string valor)
        => Todos.First(x => string.Equals(x, valor.Trim(), StringComparison.OrdinalIgnoreCase));
}
