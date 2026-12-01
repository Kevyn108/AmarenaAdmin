namespace HeladeriaAdmin.Domain.Constantes;

public static class FormasPago
{
    public const string Efectivo = "Efectivo";
    public const string Transferencia = "Transferencia";

    public static readonly IReadOnlyList<string> Todas = [Efectivo, Transferencia];

    public static bool EsValida(string? valor)
        => !string.IsNullOrWhiteSpace(valor)
           && Todas.Any(x => string.Equals(x, valor.Trim(), StringComparison.OrdinalIgnoreCase));

    public static string Normalizar(string valor)
        => Todas.First(x => string.Equals(x, valor.Trim(), StringComparison.OrdinalIgnoreCase));
}
