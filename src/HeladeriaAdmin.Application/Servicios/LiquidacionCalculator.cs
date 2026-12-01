namespace HeladeriaAdmin.Application.Servicios;

public static class LiquidacionCalculator
{
    public static decimal CalcularMonto(decimal resultadoNeto, decimal porcentajeParticipacion)
        => Math.Round(resultadoNeto * porcentajeParticipacion / 100m, 2, MidpointRounding.AwayFromZero);
}
