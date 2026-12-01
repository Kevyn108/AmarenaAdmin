using System.Globalization;

namespace HeladeriaAdmin.Web.Helpers;

public static class CopFormat
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-CO");

    public static string Moneda(decimal valor)
        => valor.ToString("C0", Cultura);
}
